using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Npgsql;
using System.Text.RegularExpressions;

using operationRoom.Models;

// Use configuration instead
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // Add console logging
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var PasswordGen = new PasswordHasher<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000")  // This is the default port for React in development mode
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
builder.Services.AddControllersWithViews();
var app = builder.Build();
app.UseCors("ReactPolicy");
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


 static string GetRawSSN(string formattedSSN)
{
    // Remove all non-digit characters
    string digitsOnly = Regex.Replace(formattedSSN, @"\D", "");
    // Ensure it's at most 14 characters
    if (digitsOnly.Length > 14)
        digitsOnly = digitsOnly.Substring(0, 14);
    return digitsOnly;
}

 app.MapPost("/login", async (LoginRequest request) =>
 {
     if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
         return Results.BadRequest("Email and password are required");

     try
     {
         await using var conn = new NpgsqlConnection(connectionString);
         await conn.OpenAsync();
         var cmd = new NpgsqlCommand(
             "SELECT id, email, password, fname, lname, gender, usertype FROM users WHERE email = @email",
             conn);
         cmd.Parameters.AddWithValue("email", request.Email);
         await using var reader = await cmd.ExecuteReaderAsync();
         if (!await reader.ReadAsync())
             return Results.Unauthorized();
            
         var userId = reader.GetInt32(0);
         var storedPassword = reader.GetString(2);
         var userType = reader.GetString(6); // Get the user type at position 6
         var verifyPassword = PasswordGen.VerifyHashedPassword(null, storedPassword, request.Password);
        
         // WARNING: This is insecure - you should use password hashing
         if (verifyPassword != PasswordVerificationResult.Success)
         {
             return Results.Unauthorized();
         }
        
         // Determine the appropriate redirect based on user type
         string redirectPath = userType.ToLower() == "patient" 
             ? "/patient-profile" 
             : "/doctor-profile";
            
         return Results.Ok(new { 
             success = true,
             message = "Login successful", 
             userId = userId,
             userType = userType,
             redirect = redirectPath
         });
     }
     catch (Exception ex)
     {
         return Results.Problem(ex.Message);
     }
 });

/*app.MapPost("/doctor-register", async (HttpRequest request) =>
{*/
/*app.MapPost("/doctor-register", async (HttpRequest request) =>
{*/
app.MapPost("/doctor-register", async (HttpRequest request, ILogger<Program> logger) =>
{
    var form = await request.ReadFromJsonAsync<DoctorRegisterRequest>();

    if (form == null)
        return Results.BadRequest("Form is empty");

    // âœ… 1. Validate before doing anything else
    var validationContext = new ValidationContext(form);
    var validationResults = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(form, validationContext, validationResults, true);

    if (!isValid)
    {
        var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
        return Results.BadRequest(new { errors });
    }

    // âœ… 2. Only connect to database after validation passes
    try
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        
        // Important: Move the transaction INSIDE the try block, AFTER validation
        await using var transaction = await conn.BeginTransactionAsync();

        try 
        {
            var securePassword = PasswordGen.HashPassword(null, form.Password); // Using null as the user object since we're just hashing

            // Check if email already exists before inserting
            var checkCmd = new NpgsqlCommand(
                "SELECT 1 FROM users WHERE email = @Email", conn, transaction);
            checkCmd.Parameters.AddWithValue("Email", form.Email);
            var exists = await checkCmd.ExecuteScalarAsync();
            if (exists != null)
            {
                await transaction.RollbackAsync();
                return Results.Conflict("Email already exists");
            }

            // Insert into users
            var userCmd = new NpgsqlCommand(
                @"INSERT INTO users (email, password, fname, lname,ssn ,address, gender, birthdate, usertype)
                VALUES (@email, @password, @fname, @lname, @ssn,@address, @gender, @birthdate, 'doctor')
                RETURNING id;", conn, transaction);

            userCmd.Parameters.AddWithValue("email", form.Email);
            userCmd.Parameters.AddWithValue("password", securePassword);
            userCmd.Parameters.AddWithValue("fname", form.FirstName);
            userCmd.Parameters.AddWithValue("lname", form.LastName);
            string rawSSN = GetRawSSN(form.ssn);
            userCmd.Parameters.AddWithValue("ssn", rawSSN);
            userCmd.Parameters.AddWithValue("address", form.Address);
            userCmd.Parameters.AddWithValue("gender", form.Gender);
            var birthdate = $"{form.BirthYear}-{form.BirthMonth.PadLeft(2, '0')}-{form.BirthDay.PadLeft(2, '0')}";
            userCmd.Parameters.AddWithValue("birthdate", DateTime.Parse(birthdate));

            var userId = (int)await userCmd.ExecuteScalarAsync();

            // Insert into doctor table
            var doctorCmd = new NpgsqlCommand(
                @"INSERT INTO doctor (id) VALUES (@id)", conn, transaction);
            doctorCmd.Parameters.AddWithValue("id", userId);
            await doctorCmd.ExecuteNonQueryAsync();

            // Get department id
            var deptCmd = new NpgsqlCommand(
                "SELECT departmentnumber FROM department WHERE departmentname = @name", conn, transaction);
            deptCmd.Parameters.AddWithValue("name", form.Department);
            var deptIdObj = await deptCmd.ExecuteScalarAsync();
            if (deptIdObj == null)
            {
                await transaction.RollbackAsync();
                return Results.BadRequest("Invalid department");
            }

            var deptId = (int)deptIdObj;

            // Insert into doctordepartment
            var insertDept = new NpgsqlCommand(
                @"INSERT INTO doctordepartment (did, dnumber) VALUES (@did, @dnumber)", conn, transaction);
            insertDept.Parameters.AddWithValue("did", userId);
            insertDept.Parameters.AddWithValue("dnumber", deptId);
            await insertDept.ExecuteNonQueryAsync();

            // Insert phone number
            var phoneCmd = new NpgsqlCommand(
                @"INSERT INTO doctorsphonenumbers (did, number) VALUES (@did, @number)", conn, transaction);
            phoneCmd.Parameters.AddWithValue("did", userId);
            phoneCmd.Parameters.AddWithValue("number", form.PhoneNumber);
            await phoneCmd.ExecuteNonQueryAsync();

            // Only commit transaction if everything succeeded
            await transaction.CommitAsync();
            return Results.Ok(new { message = "Doctor registered successfully!" });
        }
        catch (Exception ex)
        {
            // Ensure the transaction is rolled back on any exception
            await transaction.RollbackAsync();
            logger.LogError(ex, "Database operation failed during doctor registration");
            throw; // Re-throw to be caught by outer try-catch
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected registration error");
        return Results.Problem("Something went wrong during registration. Please try again.");
    }
});









//qqqqqqqqqqqqqqqqqqqqqqqqqq

app.MapPost("/patient-register", async (HttpRequest request, ILogger<Program> logger) =>
{
    var form = await request.ReadFromJsonAsync<PatientRegisterRequest>();

    if (form == null)
        return Results.BadRequest("Form is empty");

    // âœ… 1. Validate before doing anything else
    var validationContext = new ValidationContext(form);
    var validationResults = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(form, validationContext, validationResults, true);

    if (!isValid)
    {
        var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
        return Results.BadRequest(new { errors });
    }

    // âœ… 2. Only connect to database after validation passes
    try
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        
        // Important: Move the transaction INSIDE the try block, AFTER validation
        await using var transaction = await conn.BeginTransactionAsync();

        try 
        {
            // Check if email already exists before inserting
            var checkCmd = new NpgsqlCommand(
                "SELECT 1 FROM users WHERE email = @Email", conn, transaction);
            checkCmd.Parameters.AddWithValue("Email", form.Email);
            var exists = await checkCmd.ExecuteScalarAsync();
            if (exists != null)
            {
                await transaction.RollbackAsync();
                return Results.Conflict("Email already exists");
            }
            
            var securePassword = PasswordGen.HashPassword(null, form.Password);

            // Insert into users table
            var userCmd = new NpgsqlCommand(
                @"INSERT INTO users 
                    (email, password, fname, lname, ssn,address, gender, birthdate, status, usertype)
                  VALUES 
                    (@email, @password, @fname, @lname, @ssn,@address, @gender, @birthdate, @maritalStatus, 'patient')
                  RETURNING id;",
                conn, 
                transaction);
                
            // Add parameters for users table
            userCmd.Parameters.AddWithValue("email", form.Email);
            userCmd.Parameters.AddWithValue("password", securePassword); 
            userCmd.Parameters.AddWithValue("fname", form.FirstName);
            userCmd.Parameters.AddWithValue("lname", form.LastName);
            string rawSSN = GetRawSSN(form.ssn);
            userCmd.Parameters.AddWithValue("ssn", rawSSN);
            userCmd.Parameters.AddWithValue("address", form.Address);
            userCmd.Parameters.AddWithValue("gender", form.Gender);
            userCmd.Parameters.AddWithValue("maritalStatus", form.MaritalStatus);
            
            var birthdate = $"{form.BirthYear}-{form.BirthMonth.PadLeft(2, '0')}-{form.BirthDay.PadLeft(2, '0')}";
            userCmd.Parameters.AddWithValue("birthdate", DateTime.Parse(birthdate));

            // Get the new user ID
            var userId = (int)await userCmd.ExecuteScalarAsync();

            // Insert into patient table
            var patientCmd = new NpgsqlCommand(
                @"INSERT INTO patient (id, chroincdiseases, bloodgroup, insurance) 
                  VALUES (@patientId, @medicalHistory, @bloodGroup, @insurance)",
                conn, transaction);
            patientCmd.Parameters.AddWithValue("patientId", userId);
            patientCmd.Parameters.AddWithValue("medicalHistory", form.MedicalHistory);
            patientCmd.Parameters.AddWithValue("bloodGroup", form.BloodGroup);
            patientCmd.Parameters.AddWithValue("insurance", form.Insurance);
            await patientCmd.ExecuteNonQueryAsync();
            
            // Insert into patientphonenumbers table
            var phoneCmd = new NpgsqlCommand(
                @"INSERT INTO patientphonenumbers (pid, number)
                  VALUES (@userId, @phone)",
                conn,
                transaction);
                
            phoneCmd.Parameters.AddWithValue("userId", userId);
            phoneCmd.Parameters.AddWithValue("phone", form.PhoneNumber);
            await phoneCmd.ExecuteNonQueryAsync();

            // Only commit transaction if everything succeeded
            await transaction.CommitAsync();
            
            return Results.Ok(new { 
                message = "Patient registered successfully",
                userId = userId
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
        {
            // Ensure the transaction is rolled back on unique violation
            await transaction.RollbackAsync();
            return Results.Conflict("Email already exists");
        }
        catch (Exception ex)
        {
            // Ensure the transaction is rolled back on any exception
            await transaction.RollbackAsync();
            logger.LogError(ex, "Database operation failed during patient registration");
            throw; // Re-throw to be caught by outer try-catch
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected registration error");
        return Results.Problem("Something went wrong during registration. Please try again.");
    }
});

// Add this GET endpoint to fetch patient profile data
app.MapGet("/patient-profile", async (HttpRequest request, ILogger<Program> logger) =>
{
    // Get user ID from query parameter
    string userIdParam = request.Query["userId"];
    if (string.IsNullOrEmpty(userIdParam) || !int.TryParse(userIdParam, out int userId))
    {
        return Results.BadRequest("Valid user ID is required");
    }

    try
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            @"SELECT 
                u.id, u.fname, u.lname, u.gender, u.birthdate, u.email, u.address, u.ssn,
                p.bloodgroup, p.insurance, p.chroincdiseases
              FROM users u
              JOIN patient p ON u.id = p.id
              WHERE u.id = @userId", conn);
        
        cmd.Parameters.AddWithValue("userId", userId);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        
        if (!await reader.ReadAsync())
        {
            return Results.NotFound("Patient not found");
        }
        
        // Get phone number in a separate query
        await using var conn2 = new NpgsqlConnection(connectionString);
        await conn2.OpenAsync();
        var phoneCmd = new NpgsqlCommand(
            "SELECT number FROM patientphonenumbers WHERE pid = @pid LIMIT 1", conn2);
        phoneCmd.Parameters.AddWithValue("pid", userId);
        var phoneNumber = await phoneCmd.ExecuteScalarAsync() as string ?? "";

        // Format the response
        var response = new {
            id = reader.GetInt32(0),
            firstName = reader.GetString(1),
            lastName = reader.GetString(2),
            name = $"{reader.GetString(1)} {reader.GetString(2)}",
            gender = reader.GetString(3),
            birthdate = reader.GetDateTime(4).ToString("yyyy-MM-dd"),
            email = reader.GetString(5),
            address = reader.IsDBNull(6) ? "" : reader.GetString(6),
            ssn = reader.IsDBNull(7) ? "" : reader.GetString(7),
            bloodGroup = reader.GetString(8),
            insurance = reader.GetString(9),
            chronicDiseases = reader.IsDBNull(10) ? "" : reader.GetString(10),
            phoneNumber = phoneNumber
        };
        
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error fetching patient profile");
        return Results.Problem("Error retrieving patient data");
    }
});

// Add this PUT endpoint to update patient profile
app.MapPut("/patient-profile", async (HttpRequest request, ILogger<Program> logger) =>
{
    try
    {
        
        var form = await request.ReadFromJsonAsync<PatientProfileUpdateRequest>();
        
        if (form == null)
            return Results.BadRequest("Invalid data");
            
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();
        
        try
        {
            // Split the full name into first and last name
            string firstName = "";
            string lastName = "";

            if (!string.IsNullOrWhiteSpace(form.Name))
            {
                var nameParts = form.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                firstName = nameParts.Length > 0 ? nameParts[0] : "";
                lastName = nameParts.Length > 1 ? nameParts[1] : "";
                
                Console.WriteLine(lastName);
            }
            // Update users table
            var userCmd = new NpgsqlCommand(
                @"UPDATE users 
                    SET  gender =fname = @fname, lname = @lname, @gender, address = @address, email = @email
                    WHERE id = @userId", conn, transaction);

            //fname = @fname, lname = @lname,
            userCmd.Parameters.AddWithValue("fname", firstName);
            userCmd.Parameters.AddWithValue("lname", lastName);
            userCmd.Parameters.AddWithValue("gender", form.Gender);
            userCmd.Parameters.AddWithValue("address", form.Address);
            userCmd.Parameters.AddWithValue("email", form.EmailAddress);
            userCmd.Parameters.AddWithValue("userId", form.Id);
            await userCmd.ExecuteNonQueryAsync();
            
            // Update patient table
            var patientCmd = new NpgsqlCommand(
                @"UPDATE patient
                  SET bloodgroup = @bloodGroup, insurance = @insurance
                  WHERE id = @userId", conn, transaction);
                
            patientCmd.Parameters.AddWithValue("bloodGroup", form.BloodGroup);
            patientCmd.Parameters.AddWithValue("insurance", form.Insurance);
            patientCmd.Parameters.AddWithValue("userId", form.Id);
            await patientCmd.ExecuteNonQueryAsync();
            
            // Update phone number
            var phoneCmd = new NpgsqlCommand(
                @"UPDATE patientphonenumbers
                  SET number = @phoneNumber
                  WHERE pid = @userId", conn, transaction);
                
            phoneCmd.Parameters.AddWithValue("phoneNumber", form.PhoneNumber);
            phoneCmd.Parameters.AddWithValue("userId", form.Id);
            await phoneCmd.ExecuteNonQueryAsync();
            
            await transaction.CommitAsync();
            return Results.Ok(new { message = "Profile updated successfully" });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            logger.LogError(ex, "Error updating patient profile");
            throw;
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected error updating profile");
        return Results.Problem("Something went wrong while updating profile");
    }
});





app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
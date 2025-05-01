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
        var storedPassword = reader.GetString(2);
        var verifyPassword = PasswordGen.VerifyHashedPassword(null, storedPassword, request.Password);
        
        // WARNING: This is insecure - you should use password hashing
        if (verifyPassword != PasswordVerificationResult.Success)
        {
            return Results.Unauthorized();
        }
        return Results.Ok(new { message = "Login successful" });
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

    // ✅ 1. Validate before doing anything else
    var validationContext = new ValidationContext(form);
    var validationResults = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(form, validationContext, validationResults, true);

    if (!isValid)
    {
        var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
        return Results.BadRequest(new { errors });
    }

    // ✅ 2. Only connect to database after validation passes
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

    // ✅ 1. Validate before doing anything else
    var validationContext = new ValidationContext(form);
    var validationResults = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(form, validationContext, validationResults, true);

    if (!isValid)
    {
        var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
        return Results.BadRequest(new { errors });
    }

    // ✅ 2. Only connect to database after validation passes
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




app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

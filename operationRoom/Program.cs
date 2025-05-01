using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Npgsql;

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
    app.MapPost("/doctor-register", async (HttpRequest request, ILogger<Program> logger) => 
    {
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();
    
    // Start transaction
    await using var transaction = await conn.BeginTransactionAsync();

    try
    {
        var form = await request.ReadFromJsonAsync<DoctorRegisterRequest>();
        if (form == null ||
            string.IsNullOrEmpty(form.Email) ||
            string.IsNullOrEmpty(form.Password) ||
            string.IsNullOrEmpty(form.FirstName) ||
            string.IsNullOrEmpty(form.LastName) ||
            string.IsNullOrEmpty(form.Address) ||
            string.IsNullOrEmpty(form.PhoneNumber) ||
            string.IsNullOrEmpty(form.Department) ||
            string.IsNullOrEmpty(form.Gender) ||
            string.IsNullOrEmpty(form.BirthYear) ||
            string.IsNullOrEmpty(form.BirthMonth) ||
            string.IsNullOrEmpty(form.BirthDay))
        {
            return Results.BadRequest("All fields are required");
        }
        var securePassword = PasswordGen.HashPassword("password", form.Password);
        // 1. Insert into users table
        var userCmd = new NpgsqlCommand(
            @"INSERT INTO users 
                (email, password, fname, lname, address, gender, birthdate, usertype)
              VALUES 
                (@email, @password, @fname, @lname, @address, @gender, @birthdate, 'doctor')
              RETURNING id;",
            conn, 
            transaction);
        // Add parameters for users table
        userCmd.Parameters.AddWithValue("email", form.Email);
        userCmd.Parameters.AddWithValue("password", securePassword); // WARNING: Hash this in production!
        userCmd.Parameters.AddWithValue("fname", form.FirstName);
        userCmd.Parameters.AddWithValue("lname", form.LastName);
        userCmd.Parameters.AddWithValue("address", form.Address);

        userCmd.Parameters.AddWithValue("gender", form.Gender);
        
        var birthdate = $"{form.BirthYear}-{form.BirthMonth.PadLeft(2, '0')}-{form.BirthDay.PadLeft(2, '0')}";
        userCmd.Parameters.AddWithValue("birthdate", DateTime.Parse(birthdate));

        // Get the new user ID
        var userId = (int)await userCmd.ExecuteScalarAsync();

        var doctorid = new NpgsqlCommand(
            @"INSERT INTO doctor (id) VALUES (@doctorId)",
            conn, transaction);
        doctorid.Parameters.AddWithValue("doctorId", userId);
        await doctorid.ExecuteNonQueryAsync();
        
        
        
        
        // 1. Get department_id from department name
        var getDeptIdCmd = new NpgsqlCommand(
            "SELECT departmentnumber FROM department WHERE departmentname = @departmentName",
            conn, transaction);
        getDeptIdCmd.Parameters.AddWithValue("departmentName", form.Department);
        var deptIdObj = await getDeptIdCmd.ExecuteScalarAsync();

        if (deptIdObj == null)
        {
            // Handle case where department does not exist
            return Results.BadRequest("Department not found");
        }
        var departmentId = (int)deptIdObj;

// 2. Now use departmentId when inserting into doctordepartment
        var deptCmd = new NpgsqlCommand(
            @"INSERT INTO doctordepartment (did, dnumber)
      VALUES (@userId, @departmentId)",
            conn, transaction);
        deptCmd.Parameters.AddWithValue("userId", userId);
        deptCmd.Parameters.AddWithValue("departmentId", departmentId);
        await deptCmd.ExecuteNonQueryAsync();
        
        
        

        // 3. Insert into doctorsphonenumbers table
        var phoneCmd = new NpgsqlCommand(
            @"INSERT INTO doctorsphonenumbers (did, number)
              VALUES (@userId, @phone)",
            conn,
            transaction);
            
        phoneCmd.Parameters.AddWithValue("userId", userId);
        phoneCmd.Parameters.AddWithValue("phone", form.PhoneNumber);
        await phoneCmd.ExecuteNonQueryAsync();

        // Commit if all succeeded
        await transaction.CommitAsync();
        
        return Results.Ok(new { 
            message = "Doctor registered successfully",
            userId = userId
        });
    }
    catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
    {
        await transaction.RollbackAsync();
        return Results.Conflict("Email already exists");
    }
    catch (Exception ex)
    {
        /*await transaction.RollbackAsync();
        return Results.Problem($"Registration failed: {ex.Message}");*/
        logger.LogError(ex, "Registration failed: {ErrorMessage}", ex.Message);
        await transaction.RollbackAsync();
        return Results.Problem($"Registration failed: {ex.Message}");
    }
});





















//qqqqqqqqqqqqqqqqqqqqqqqqqq

 app.MapPost("/patient-register", async (HttpRequest request, ILogger<Program> logger) => 
    {
        
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();
    
    // Start transaction
    await using var transaction = await conn.BeginTransactionAsync();

    try
    {
        var form = await request.ReadFromJsonAsync<PatientRegisterRequest>();
        if (form == null ||
            string.IsNullOrEmpty(form.Email) ||
            string.IsNullOrEmpty(form.Password) ||
            string.IsNullOrEmpty(form.FirstName) ||
            string.IsNullOrEmpty(form.LastName) ||
            string.IsNullOrEmpty(form.Address) ||
            string.IsNullOrEmpty(form.PhoneNumber) ||
            string.IsNullOrEmpty(form.MaritalSatus) ||
            string.IsNullOrEmpty(form.Gender) ||
            string.IsNullOrEmpty(form.BirthYear) ||
            string.IsNullOrEmpty(form.BirthMonth) ||
            string.IsNullOrEmpty(form.BirthDay) ||
            string.IsNullOrEmpty(form.MedicalHistory) ||
            string.IsNullOrEmpty(form.BloodGroup) ||
            string.IsNullOrEmpty(form.Insurance))
        {
            return Results.BadRequest("All fields are required");
        }
        var securePassword = PasswordGen.HashPassword("password", form.Password);
        // 1. Insert into users table
        var userCmd = new NpgsqlCommand(
            @"INSERT INTO users 
                (email, password, fname, lname, address, gender, birthdate, usertype)
              VALUES 
                (@email, @password, @fname, @lname, @address, @gender, @birthdate, 'doctor')
              RETURNING id;",
            conn, 
            transaction);
        // Add parameters for users table
        userCmd.Parameters.AddWithValue("email", form.Email);
        userCmd.Parameters.AddWithValue("password", securePassword); // WARNING: Hash this in production!
        userCmd.Parameters.AddWithValue("fname", form.FirstName);
        userCmd.Parameters.AddWithValue("lname", form.LastName);
        userCmd.Parameters.AddWithValue("address", form.Address);

        userCmd.Parameters.AddWithValue("gender", form.Gender);
        
        var birthdate = $"{form.BirthYear}-{form.BirthMonth.PadLeft(2, '0')}-{form.BirthDay.PadLeft(2, '0')}";
        userCmd.Parameters.AddWithValue("birthdate", DateTime.Parse(birthdate));

        // Get the new user ID
        var userId = (int)await userCmd.ExecuteScalarAsync();

        var doctorid = new NpgsqlCommand(
            @"INSERT INTO doctor (id) VALUES (@doctorId)",
            conn, transaction);
        doctorid.Parameters.AddWithValue("doctorId", userId);
        await doctorid.ExecuteNonQueryAsync();
        
        
        
        
        // 1. Get department_id from department name
        var getDeptIdCmd = new NpgsqlCommand(
            "SELECT departmentnumber FROM department WHERE departmentname = @departmentName",
            conn, transaction);
        getDeptIdCmd.Parameters.AddWithValue("departmentName", form.Department);
        var deptIdObj = await getDeptIdCmd.ExecuteScalarAsync();

        if (deptIdObj == null)
        {
            // Handle case where department does not exist
            return Results.BadRequest("Department not found");
        }
        var departmentId = (int)deptIdObj;

// 2. Now use departmentId when inserting into doctordepartment
        var deptCmd = new NpgsqlCommand(
            @"INSERT INTO doctordepartment (did, dnumber)
      VALUES (@userId, @departmentId)",
            conn, transaction);
        deptCmd.Parameters.AddWithValue("userId", userId);
        deptCmd.Parameters.AddWithValue("departmentId", departmentId);
        await deptCmd.ExecuteNonQueryAsync();
        
        
        

        // 3. Insert into doctorsphonenumbers table
        var phoneCmd = new NpgsqlCommand(
            @"INSERT INTO doctorsphonenumbers (did, number)
              VALUES (@userId, @phone)",
            conn,
            transaction);
            
        phoneCmd.Parameters.AddWithValue("userId", userId);
        phoneCmd.Parameters.AddWithValue("phone", form.PhoneNumber);
        await phoneCmd.ExecuteNonQueryAsync();

        // Commit if all succeeded
        await transaction.CommitAsync();
        
        return Results.Ok(new { 
            message = "Doctor registered successfully",
            userId = userId
        });
    }
    catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
    {
        await transaction.RollbackAsync();
        return Results.Conflict("Email already exists");
    }
    catch (Exception ex)
    {
        /*await transaction.RollbackAsync();
        return Results.Problem($"Registration failed: {ex.Message}");*/
        logger.LogError(ex, "Registration failed: {ErrorMessage}", ex.Message);
        await transaction.RollbackAsync();
        return Results.Problem($"Registration failed: {ex.Message}");
    }
});












app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

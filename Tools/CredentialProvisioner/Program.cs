// See https://aka.ms/new-console-template for more information
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ScottishGlenApp.Services;
using System.Text;
using System.Data;
Console.WriteLine("ScottishGlen Credential Provisioning");
Console.WriteLine("--------------------");
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.Development.json", optional: true)
    .Build();
string? connectionString = configuration
    .GetConnectionString("ScottishGlenDatabase");
if (string.IsNullOrWhiteSpace(connectionString)){
    Console.WriteLine("Database configuration unavailable.");
    return;
}
try{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("Database connection successful.");
    Console.Write("Enter employee email: ");
    string? email = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(email) || email.Length > 255){
        Console.WriteLine("Invalid email address.");
        return;
    }
    const string lookupQuery = @"
    SELECT employeeID, firstName, lastName,
        CASE
            WHEN passwordHash IS NULL THEN 0
            ELSE 1
            END AS HasPassword
    FROM dbo.Employee
    WHERE email = @Email";
    using var lookupCommand = new SqlCommand(lookupQuery, connection);
    lookupCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;
    int employeeID;
    using (var reader = lookupCommand.ExecuteReader()){
        if(!reader.Read()){
            Console.WriteLine("Employee not found.");
            return;
        }
        employeeID = reader.GetInt32(0);
        string firstName = reader.GetString(1);
        string lastName = reader.GetString(2);
        bool hasPassword = reader.GetInt32(3) == 1;
        if(hasPassword){
            Console.WriteLine("Credentials are already configured for this employee.");
            return;
        }    
        Console.WriteLine($"Employee found: {firstName} {lastName}");
        Console.WriteLine("Employee eligible for credential provisioning.");
        }
        Console.Write("Enter password: ");
        string password = ReadPassword();
        if(string.IsNullOrWhiteSpace(password)||password.Length <15 || password.Length >128)
        {Console.WriteLine( "Password must contain between 15 and 128 characters.");
        return;}
        Console.WriteLine("Confirm password: ");
        string confirmPassword = ReadPassword();
        if (password != confirmPassword){
            Console.WriteLine("Passwords do not match.");
            return;

        } 
        Console.WriteLine("Password validation successful.");
        IPasswordHasher passwordHasher = new PasswordHasher();
        string passwordHash = passwordHasher.HashPassword(password);
        const string updateQuery = @"
            UPDATE dbo.Employee
            SET passwordHash = @PasswordHash
            WHERE employeeID = @EmployeeID
            AND passwordHash IS NULL";
        using var updateCommand = new SqlCommand(
            updateQuery, connection);
        updateCommand.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 512).Value = passwordHash;
        updateCommand.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
        int rowsAffected = updateCommand.ExecuteNonQuery();
        if(rowsAffected ==1){
            Console.WriteLine("Employee credentials configured successfully.");

        }else{
            Console.WriteLine("Credentials could not be configured. No records updated.");
        }
    } catch(SqlException){
    Console.WriteLine("Unable to complete the database operation.");

}
static string ReadPassword(){
    var password = new StringBuilder();
    while(true){
        ConsoleKeyInfo key = Console.ReadKey(true);
        if(key.Key == ConsoleKey.Enter){
            Console.WriteLine();
            break;
        }
        if(key.Key == ConsoleKey.Backspace){
            if (password.Length >0){
                password.Length--;
                Console.Write("\b \b");
            }
        }
        else if(!char.IsControl(key.KeyChar)){
            password.Append(key.KeyChar);
            Console.Write("*");
        }
    }
    return password.ToString();
}
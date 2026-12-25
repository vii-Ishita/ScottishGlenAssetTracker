using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.DTOs;
namespace ScottishGlenApp.Services;
public class AuthService:IAuthService{
    private readonly ScottishGlenDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    public AuthService(ScottishGlenDbContext context, IPasswordHasher passwordHasher){
        _context = context;
        _passwordHasher = passwordHasher;

    }
    public AuthenticatedUserDto? Authenticate(string email, string password){
        if(string.IsNullOrWhiteSpace(email)||string.IsNullOrEmpty(password)){
            return null;
        }
        email = email.Trim();
        if (email.Length >255 || password.Length >128){
            return null;

        }
        var employee = _context.Employees
            .AsNoTracking()
            .Where(e=> e.email == email)
            .Select(e=>new{
                e.employeeID,
                e.firstName,
                e.lastName,
                e.departmentID,
                e.passwordHash
            })
            .SingleOrDefault();
            if(employee==null||string.IsNullOrWhiteSpace(employee.passwordHash)){
                _passwordHasher.HashPassword(password);
                return null;
            }
            bool isValidPassword = _passwordHasher.VerifyPassword(password, employee.passwordHash);
            if(!isValidPassword){
                return null;
            }
            return new AuthenticatedUserDto{
                EmployeeID = employee.employeeID,
                FullName = $"{employee.firstName} {employee.lastName}",
                DepartmentID = employee.departmentID
            };
    }
}
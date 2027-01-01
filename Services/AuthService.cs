using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.DTOs;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp.Services;
public class AuthService:IAuthService{
    private readonly ScottishGlenDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAppLogger _logger;
    public AuthService(ScottishGlenDbContext context, IPasswordHasher passwordHasher, IAppLogger logger){
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;

    }
    public AuthenticatedUserDto? Authenticate(string email, string password){
       email = email?.Trim() ?? string.Empty;
       var errors = LoginValidator.Validate(email,password);
       if(errors.Count>0){
        _logger.LogAuthentication(false);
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
                _logger.LogAuthentication(false);
                return null;
            }
            bool isValidPassword = _passwordHasher.VerifyPassword(password, employee.passwordHash);
            if(!isValidPassword){
                _logger.LogAuthentication(false);
                return null;
            }
            _logger.LogAuthentication(true, employee.employeeID);
            return new AuthenticatedUserDto{
                EmployeeID = employee.employeeID,
                FullName = $"{employee.firstName} {employee.lastName}",
                DepartmentID = employee.departmentID
            };
    }
}
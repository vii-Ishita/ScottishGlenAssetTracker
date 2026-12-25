using ScottishGlenApp.DTOs;
namespace ScottishGlenApp.Services;
public interface IAuthService{
    AuthenticatedUserDto? Authenticate( string email, string password);
}
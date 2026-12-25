using ScottishGlenApp.DTOs;
namespace ScottishGlenApp.Services;
public class SessionContext{
    public AuthenticatedUserDto? CurrentUser {get; private set;}
    public bool IsAuthenticated => CurrentUser !=null;
    public void StartSession(AuthenticatedUserDto user){
        ArgumentNullException.ThrowIfNull(user);
        CurrentUser = user;
    }
    public void EndSession(){
        CurrentUser = null;
    }
}
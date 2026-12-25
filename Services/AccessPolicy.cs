namespace ScottishGlenApp.Services;
public class AccessPolicy : IAccessPolicy{
    private readonly SessionContext _sessionContext;
    private const int ITDepartmentID =5;
    public AccessPolicy(SessionContext sessionContext){
        _sessionContext = sessionContext;
    }
    public bool IsITAdmin => _sessionContext.CurrentUser?.DepartmentID == ITDepartmentID;
    public int CurrentEmployeeID => _sessionContext.CurrentUser?.EmployeeID?? throw new UnauthorizedAccessException("An authenticated session is required.");
    public bool CanViewAsset (int employeeID){
        if(!_sessionContext.IsAuthenticated){
            return false;
        }
        return IsITAdmin || CurrentEmployeeID == employeeID;
    } 
    public void RequireITAdmin(){
        if(!IsITAdmin){
            throw new UnauthorizedAccessException("You do not have permission to perform this action.");
        }
    }
}
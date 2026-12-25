namespace ScottishGlenApp.Services;
public interface IAccessPolicy{
    bool IsITAdmin { get;}
    int CurrentEmployeeID {get;}
    bool CanViewAsset(int employeeID);
    void RequireITAdmin();
}
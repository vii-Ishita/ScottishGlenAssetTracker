namespace ScottishGlenApp.DTOs;
public class AuthenticatedUserDto{
    public int EmployeeID{get; init;}
    public string FullName {get; init;} = string.Empty;
    public int DepartmentID {get; init;}
}
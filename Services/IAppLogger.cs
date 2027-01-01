namespace ScottishGlenApp.Services;
public interface IAppLogger{
    void LogError(string operation, Exception exception);
    void LogAuthentication(bool successful, int? employeeID = null);
    void LogVulnerabilityCheck(int softwareID, string outcome);
}
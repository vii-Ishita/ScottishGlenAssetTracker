using System.IO;
namespace ScottishGlenApp.Services;
public class FileAppLogger : IAppLogger{
    private readonly string _logDirectory;
    private readonly object _lock = new object();
    public FileAppLogger(){
        _logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ScottishGlen", "Logs");
    }
    private void WriteLog(string fileName, string message){
        try{
            lock(_lock){
                Directory.CreateDirectory(_logDirectory);
                string filePath = Path.Combine(_logDirectory, fileName);
                string entry = $"{DateTimeOffset.UtcNow:O} | {message}";
                File.AppendAllText(filePath, entry + Environment.NewLine); 
            }
        }
        catch(IOException){
            System.Diagnostics.Debug.WriteLine("Unable to write application log.");
        }catch(UnauthorizedAccessException){
            System.Diagnostics.Debug.WriteLine("Application log access denied.");
        }
    }
    public void LogError(string operation, Exception exception){
        WriteLog("errors.log", $"ERROR | Operation={operation}|Type={exception.GetType().Name}");
    }
    public void LogAuthentication(bool successful, int? employeeID = null){
        if(successful){
            WriteLog("authentication.log", $"INFO | Login successful | EmployeeID={employeeID}");
        }else{
            WriteLog("authentication.log", "WARNING | Login failed");
        }
    }
    public void LogVulnerabilityCheck(int softwareID, string outcome){
        WriteLog("vulnerability.log", $"INFO | SoftwareID={softwareID} | Outcome={outcome}");
    }
}
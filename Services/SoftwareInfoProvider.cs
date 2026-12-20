using System.Management;

namespace ScottishGlenApp.Services
{
public class SoftwareInfoProvider : ISoftwareInfoProvider
{
    public string GetOSName()
    {
        return GetOSProperty("Caption");
    }
    public string GetOSVersion(){
        return GetOSProperty ("Version");

    }
    public string GetOSManufacturer(){
        return GetOSProperty("Manufacturer");
    }
    private string GetOSProperty(string propertyName){
        try{
            using var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM Win32_OperatingSystem");
            using var results = searcher.Get();
            foreach (ManagementObject os in results){
                string? value = os[propertyName]?.ToString();
                return string.IsNullOrWhiteSpace(value) ? "Unknown": value.Trim();

            }
        }
        catch(ManagementException){
            return "Unknown";
        }
        catch (UnauthorizedAccessException){
            return "Unknown";

        }
        catch (System.Runtime.InteropServices.COMException){
        return "Unknown";
        }
        
            return "Unknown";
        }
    }
}
 

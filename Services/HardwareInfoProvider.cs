using System.Management;
using System.Net;
using System.Net.Sockets;

namespace ScottishGlenApp.Services;
public class HardwareInfoProvider : IHardwareInfoProvider
{
    public string GetSystemName()
    {
        return Environment.MachineName;
    }
    public string GetModel(){
        return GetComputerProperty ("Model");

    }
    public string GetManufacturer(){
        return GetComputerProperty("Manufacturer");
    }
    public string GetSystemType(){
        return GetComputerProperty("SystemType");
    }
    private string GetComputerProperty(string propertyName){
        try{
            using var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM Win32_ComputerSystem");
            using var results = searcher.Get();
            foreach (ManagementObject computer in results){
            using (computer){
                string? value = computer[propertyName]?.ToString()?.Trim();
                return string.IsNullOrWhiteSpace(value)
                    ? "Unknown"
                    :value;
            }

            }
        }
        catch(ManagementException){
            return "Unknown";
        }
        catch (UnauthorizedAccessException){
            return "Unknown";

        }
        return "Unknown";
        }
        public string GetIPAddress()
        {
            try{
                var ipAddresses=Dns.GetHostAddresses(Dns.GetHostName());
                foreach (var ip in ipAddresses){
                    if (ip.AddressFamily == AddressFamily.InterNetwork){
                        return ip.ToString();
                    }
                }
            }
            catch (SocketException)
            {
                return string.Empty;

            }
            return string.Empty;
        }
 }
 

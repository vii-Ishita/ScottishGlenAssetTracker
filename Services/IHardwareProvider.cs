namespace ScottishGlenApp.Services;
public interface IHardwareInfoProvider
{
    string GetSystemName();
    string GetModel();
    string GetManufacturer();
    string GetSystemType();
    string GetIPAddress();
}
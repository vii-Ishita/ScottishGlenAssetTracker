namespace ScottishGlenApp.Services{
    public interface ISoftwareInfoProvider{
        string GetOSName();
        string GetOSVersion();
        string GetOSManufacturer();
    }
}
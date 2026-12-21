using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public interface ISoftwareService{
    void AddSoftware(Software software);
    List<Software> GetAllSoftware();
    Software? GetSoftwareById(int softwareID);
    void UpdateSoftware(Software software);
    void DeleteSoftware(int softwareID);
}
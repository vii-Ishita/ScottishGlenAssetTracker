using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public interface IAssetService{
    void AddAsset (Asset asset);
    List<Asset> GetAllAssets();
    Asset? GetAssetById(int assetID);
    void UpdateAsset(Asset asset);
    void DeleteAsset(int assetID);
    List<Employee> GetEmployeesForAssignment();
    int GetTotalAssetCount();
    int GetAssignedAssetCount();
    List<Asset> GetRecentAssets();

}
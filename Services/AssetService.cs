using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public class AssetService : IAssetService
{
    private readonly ScottishGlenDbContext _dbContext;
    public AssetService(ScottishGlenDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public void AddAsset (Asset asset){
        try{
            _dbContext.Assets.Add(asset);
            _dbContext.SaveChanges();
        }
        catch(DbUpdateException)
        {
            _dbContext.Entry(asset).State = EntityState.Detached;
            throw;
        }
    }
    public List<Asset> GetAllAssets()
    {
        return _dbContext.Assets
            .AsNoTracking()
            .ToList();
    }
    public Asset? GetAssetById(int assetID)
    {
        return _dbContext.Assets
            .AsNoTracking()
            .FirstOrDefault(a => a.assetID == assetID);
    }
    public void UpdateAsset(Asset asset){
        var existingAsset = _dbContext.Assets
            .FirstOrDefault(a => a.assetID == asset.assetID);
            if (existingAsset == null){
                throw new InvalidOperationException("Asset not found");
            }
            existingAsset.systemName = asset.systemName;
            existingAsset.model = asset.model;
            existingAsset.manufacturer = asset.manufacturer;
            existingAsset.type = asset.type;
            existingAsset.ipAddress = asset.ipAddress;
            existingAsset.purchaseDate = asset.purchaseDate;
            existingAsset.notes = asset.notes;
            existingAsset.employeeID = asset.employeeID;
            try{
                _dbContext.SaveChanges();
            }
            catch(DbUpdateException)
            {
                _dbContext.Entry(existingAsset).State = EntityState.Detached;
                throw;
            }
    }
    public void DeleteAsset(int assetID){
        var existingAsset = _dbContext.Assets
            .FirstOrDefault(a=>a.assetID ==assetID);
        if (existingAsset == null){
            throw new InvalidOperationException("Asset not found.");
        }
        try{
            _dbContext.Assets.Remove(existingAsset);
            _dbContext.SaveChanges();
        }
        catch(DbUpdateException){
            _dbContext.Entry(existingAsset).State = EntityState.Unchanged;
            throw;
        }
    }
    public List<Employee> GetEmployeesForAssignment(){
        return _dbContext.Employees
            .AsNoTracking()
            .ToList();
    }
    public int GetTotalAssetCount(){
        return _dbContext.Assets.Count();
    }
    public int GetAssignedAssetCount(){
        return _dbContext.Assets.Count(a=>a.employeeID !=0);
    }
    public List<Asset> GetRecentAssets(){
        return _dbContext.Assets
            .AsNoTracking()
            .OrderByDescending(a=>a.assetID)
            .Take(5)
            .ToList();
    }
}
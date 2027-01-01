using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp.Services;
public class AssetService : IAssetService
{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAccessPolicy _accessPolicy;
    public AssetService(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy)
    {
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
    }
    private void ValidateAsset(Asset asset){
        ArgumentNullException.ThrowIfNull(asset);
        var errors = AssetValidator.Validate(
            asset.systemName,
            asset.model,
            asset.manufacturer,
            asset.type,
            asset.ipAddress,
            asset.purchaseDate,
            asset.employeeID
        );
        if(errors.Count >0){
            throw new ArgumentException(string.Join(Environment.NewLine, errors.Values));

        }
        if(!_dbContext.Employees.Any(e=> e.employeeID == asset.employeeID)){
            throw new ArgumentException("The selected employee does not exist.");
        }
    }
    private IQueryable<Asset> GetAccessibleAssets(){
        var query = _dbContext.Assets.AsNoTracking();
        if(_accessPolicy.IsITAdmin){
            return query;
        }
        int employeeID = _accessPolicy.CurrentEmployeeID;
        return query.Where(a=>a.employeeID == employeeID);
    }
    public void AddAsset (Asset asset){
        _accessPolicy.RequireITAdmin();
        ValidateAsset (asset);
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
        return GetAccessibleAssets()
            .ToList();
    }
    public Asset? GetAssetById(int assetID)
    {
        return GetAccessibleAssets()
            .FirstOrDefault(a => a.assetID == assetID);
    }
    public void UpdateAsset(Asset asset){
        _accessPolicy.RequireITAdmin();
        ValidateAsset(asset);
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
        _accessPolicy.RequireITAdmin();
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
        _accessPolicy.RequireITAdmin();
        return _dbContext.Employees
            .AsNoTracking()
            .Select(e=> new Employee{
                employeeID = e.employeeID,
                firstName = e.firstName,
                lastName = e.lastName,
                email = e.email,
                departmentID = e.departmentID
            })
            .ToList();
    }
    public int GetTotalAssetCount(){
        return GetAccessibleAssets().Count();
    }
    public int GetAssignedAssetCount(){
        return GetAccessibleAssets().Count(a=>a.employeeID !=0);
    }
    public List<Asset> GetRecentAssets(){
        return GetAccessibleAssets()
            .OrderByDescending(a=>a.assetID)
            .Take(5)
            .ToList();
    }
}
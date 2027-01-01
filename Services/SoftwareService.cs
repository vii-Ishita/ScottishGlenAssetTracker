using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp.Services;
public class SoftwareService : ISoftwareService{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAccessPolicy _accessPolicy;
    public SoftwareService(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy){
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
    }
    private void ValidateSoftware(Software software){
        ArgumentNullException.ThrowIfNull(software);
        var errors = SoftwareValidator.Validate(
            software.softwareName,
            software.version,
            software.manufacturer
        );
        if(errors.Count > 0){
            throw new ArgumentException(string.Join(Environment.NewLine, errors.Values));
        }
    }
    private IQueryable<Software> GetAccessibleSoftware(){
        var query = _dbContext.SoftwareAssets.AsNoTracking();
        if(_accessPolicy.IsITAdmin){
            return query;
        }
        int employeeID = _accessPolicy.CurrentEmployeeID;
        return query.Where(software => _dbContext.AssetSoftwareLinks.Any(link => link.softwareID == software.softwareID &&
        _dbContext.Assets.Any(asset => asset.assetID == link.assetID && asset.employeeID == employeeID)));
    }
    public void AddSoftware(Software software){
        _accessPolicy.RequireITAdmin();
        ValidateSoftware(software);
        try {
            _dbContext.SoftwareAssets.Add(software);
            _dbContext.SaveChanges();
        }
        catch (DbUpdateException){
            _dbContext.Entry(software).State = EntityState.Detached;
            throw;
        }
    }
    public List<Software> GetAllSoftware(){
        return GetAccessibleSoftware()
            .OrderBy(s=>s.softwareID)
            .ToList();
    }
    public Software? GetSoftwareById(int softwareID){
        return GetAccessibleSoftware()
            .FirstOrDefault(s=>s.softwareID == softwareID);
    }
    public void UpdateSoftware(Software software){
        _accessPolicy.RequireITAdmin();
        ValidateSoftware(software);
        var existingSoftware = _dbContext.SoftwareAssets
            .FirstOrDefault(s =>s.softwareID == software.softwareID);
        if (existingSoftware == null){
            throw new InvalidOperationException("Software not found.");

        }
        existingSoftware.softwareName = software.softwareName;
        existingSoftware.version = software.version;
        existingSoftware.manufacturer = software.manufacturer;
        try{
            _dbContext.SaveChanges();
        }
        catch(DbUpdateException){
            _dbContext.Entry(existingSoftware).State = EntityState.Detached;
            throw;
        }
    }
    public void DeleteSoftware(int softwareID){
        _accessPolicy.RequireITAdmin();
        var existingSoftware = _dbContext.SoftwareAssets
        .FirstOrDefault(s=>s.softwareID == softwareID);
        if (existingSoftware == null){
            throw new InvalidOperationException("Software not found");
        }
        try{
            _dbContext.SoftwareAssets.Remove(existingSoftware);
            _dbContext.SaveChanges();
        }
        catch(DbUpdateException){
            _dbContext.Entry(existingSoftware).State = EntityState.Unchanged;
            throw;
        }
    }
}
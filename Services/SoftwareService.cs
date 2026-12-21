using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public class SoftwareService : ISoftwareService{
    private readonly ScottishGlenDbContext _dbContext;
    public SoftwareService(ScottishGlenDbContext dbContext){
        _dbContext = dbContext;
    }
    public void AddSoftware(Software software){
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
        return _dbContext.SoftwareAssets
            .AsNoTracking()
            .OrderBy(s=>s.softwareID)
            .ToList();
    }
    public Software? GetSoftwareById(int softwareID){
        return _dbContext.SoftwareAssets
            .AsNoTracking()
            .FirstOrDefault(s=>s.softwareID == softwareID);
    }
    public void UpdateSoftware(Software software){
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public class AssetSoftwareService : IAssetSoftwareService{
    private readonly ScottishGlenDbContext _dbContext;
    public AssetSoftwareService(ScottishGlenDbContext dbContext){
        _dbContext = dbContext;
    }
    public bool LinkExists(int assetID, int softwareID){
        return _dbContext.AssetSoftwareLinks
            .Any(link => link.assetID == assetID && link.softwareID == softwareID);
        }
  public DateTime CreateLink(int assetID, int softwareID){
    if(LinkExists(assetID, softwareID)){
        throw new InvalidOperationException(
            "This software is already linked to the selected hardware."
        );
    }
    AssetSoftware newLink = new AssetSoftware{
        assetID = assetID,
        softwareID = softwareID,
        linkDate = DateTime.Today
    };
    try{
        _dbContext.AssetSoftwareLinks.Add(newLink);
        _dbContext.SaveChanges();
        return newLink.linkDate;
    }
    catch (DbUpdateException){
        _dbContext.Entry(newLink).State = EntityState.Detached;
        throw;
    }
 }
}

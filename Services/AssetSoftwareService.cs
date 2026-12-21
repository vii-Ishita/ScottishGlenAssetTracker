using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
using System.Collections.Generic;
using ScottishGlenApp.DTOs;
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
 public List<LinkedSoftwareDto> GetSoftwareForAsset(int assetID){
    return(
        from link in _dbContext.AssetSoftwareLinks.AsNoTracking()
        join software in _dbContext.SoftwareAssets
            on link.softwareID equals software.softwareID
        where link.assetID == assetID
        orderby software.softwareName
        select new LinkedSoftwareDto{
            SoftwareID = software.softwareID,
            SoftwareName = software.softwareName,
            Version = software.version,
            Manufacturer = software.manufacturer,
            LinkDate = link.linkDate
        }
    ).ToList();
 }
    public List<LinkedHardwareDto> GetHardwareForSoftware(int softwareID){
    return(
        from link in _dbContext.AssetSoftwareLinks.AsNoTracking()
        join asset in _dbContext.Assets
            on link.assetID equals asset.assetID
        where link.softwareID == softwareID
        orderby asset.systemName
        select new LinkedHardwareDto{
            AssetID = asset.assetID,
            SystemName = asset.systemName,
            Model = asset.model,
            Manufacturer = asset.manufacturer,
            LinkDate = link.linkDate
        }
    ).ToList();
 }
}

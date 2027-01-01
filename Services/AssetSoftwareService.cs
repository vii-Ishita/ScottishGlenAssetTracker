using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
using ScottishGlenApp.Models;
using System.Collections.Generic;
using ScottishGlenApp.Validation;
using ScottishGlenApp.DTOs;
namespace ScottishGlenApp.Services;
public class AssetSoftwareService : IAssetSoftwareService{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAccessPolicy _accessPolicy;
    public AssetSoftwareService(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy){
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
    }
    private IQueryable<AssetSoftware> GetAccessibleLinks(){
        var query = _dbContext.AssetSoftwareLinks
            .AsNoTracking();
        if(_accessPolicy.IsITAdmin){
            return  query;
        }
        int employeeID = _accessPolicy.CurrentEmployeeID;
        return query.Where(link => _dbContext.Assets.Any(asset => asset.assetID == link.assetID && asset.employeeID == employeeID));
    }
    public bool LinkExists(int assetID, int softwareID){
        return GetAccessibleLinks()
            .Any(link => link.assetID == assetID && link.softwareID == softwareID);
        }
  public DateTime CreateLink(int assetID, int softwareID){
    _accessPolicy.RequireITAdmin();
    var errors = LinkValidator.Validate(assetID, softwareID);
    if(errors.Count >0){
        throw new ArgumentException(string.Join(Environment.NewLine, errors.Values));
    }
    if(!_dbContext.Assets.Any(a=>a.assetID == assetID)){
        throw new ArgumentException("The selected hardware no longer exists.");
    }
    if(!_dbContext.SoftwareAssets.Any(s=> s.softwareID == softwareID)){
        throw new ArgumentException("The selected software no longer exists.");
    }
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
        from link in GetAccessibleLinks()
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
        from link in GetAccessibleLinks()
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

using System;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public interface IAssetSoftwareService{
   bool LinkExists(int assetID, int softwareID);
   DateTime CreateLink(int assetID, int softwareID);

}
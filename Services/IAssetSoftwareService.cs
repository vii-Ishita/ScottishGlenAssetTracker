using System;
using System.Collections.Generic;
using ScottishGlenApp.DTOs;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Services;
public interface IAssetSoftwareService{
   bool LinkExists(int assetID, int softwareID);
   DateTime CreateLink(int assetID, int softwareID);
   List<LinkedSoftwareDto> GetSoftwareForAsset(int assetID);
   List<LinkedHardwareDto> GetHardwareForSoftware(int softwareID);

}
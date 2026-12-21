using System;
namespace ScottishGlenApp.DTOs;
public class LinkedHardwareDto{
    public int AssetID {get; set;}
    public string SystemName {get; set;} = string.Empty;
    public string Model {get; set;} =string.Empty;
    public string Manufacturer {get; set;} = string.Empty;
    public DateTime LinkDate {get; set;}
}
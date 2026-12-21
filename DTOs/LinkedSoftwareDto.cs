using System;
namespace ScottishGlenApp.DTOs;
public class LinkedSoftwareDto{
    public int SoftwareID {get; set;}
    public string SoftwareName {get; set;} = string.Empty;
    public string Version {get; set;} =string.Empty;
    public string Manufacturer {get; set;} = string.Empty;
    public DateTime LinkDate {get; set;}
}
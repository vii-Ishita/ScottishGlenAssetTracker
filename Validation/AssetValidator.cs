using System;
using System.Collections.Generic;
namespace ScottishGlenApp.Validation;
public static class AssetValidator{
    public static Dictionary<string, string> Validate(
        string? systemName,
        string? model,
        string? manufacturer,
        string? type,
        string? ipAddress,
        DateTime? purchaseDate,
        int employeeID
    ){
    var errors = new Dictionary<string, string>();
    if(!InputValidator.IsRequired(systemName)){
        errors["SystemName"]="System name is required";
    }else if(!InputValidator.IsWithinLength(systemName, 100)){
        errors["SystemName"]="System name cannot exceed 100 characters.";
    } if(!InputValidator.IsRequired(model)|| string.Equals(model?.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase)){
        errors["Model"] = "Hardware model is required.";
    } else if(!InputValidator.IsWithinLength(model, 100)){
        errors["Model"]="Model cannot exceed 100 characters.";
    }
    if(!InputValidator.IsRequired(manufacturer) ||string.Equals(manufacturer?.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase)){
        errors["Manufacturer"] = "Please enter a valid manufacturer.";
    } else if(!InputValidator.IsWithinLength(manufacturer, 100)){
        errors["Manufacturer"]="Manufacturer cannot exceed 100 characters.";
    } if(!InputValidator.IsRequired(type)||string.Equals(type?.Trim(), "Unknown",StringComparison.OrdinalIgnoreCase)){
        errors["Type"]="Hardware type is required";
    }else if(!InputValidator.IsWithinLength(type, 50)){
        errors["Type"]="Hardware type cannot exceed 50 characters.";
    }
    if(!InputValidator.IsValidIPAddress(ipAddress)){
        errors["IPAddress"]="Please provide a valid IPv4 or IPv6 address.";
    }
    if(!InputValidator.IsValidPurchaseDate(purchaseDate)){
        errors["PurchaseDate"]="Purchase date cannot be in the future";
    }
    if(employeeID <= 0){
        errors["Employee"]="Please select an employee";
    }
    return errors;
    }
}
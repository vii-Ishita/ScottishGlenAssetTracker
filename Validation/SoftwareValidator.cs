using System;
using System.Collections.Generic;
namespace ScottishGlenApp.Validation;
public static class SoftwareValidator{
    public static Dictionary<string, string> Validate(
        string? softwareName,
        string? version,
        string? manufacturer
    )
    {
        var errors = new Dictionary<string, string>();
        if(!InputValidator.IsRequired(softwareName)||string.Equals(softwareName? .Trim(), "Unknown", StringComparison.OrdinalIgnoreCase)){
            errors["SoftwareName"] = "Software name is required.";
        }else if(!InputValidator.IsWithinLength(softwareName, 150)){
            errors["SoftwareName"] = "Software name cannot exceed 150 characters";
        }
        if(!InputValidator.IsRequired(version)||string.Equals(version?.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase)){
            errors["Version"] = "Software version is required";
        }else if(!InputValidator.IsWithinLength(version, 100)){
            errors["Version"]="Version cannot exceed 100 characters.";
        }
        if(!InputValidator.IsRequired(manufacturer) ||string.Equals(manufacturer?.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase)){
            errors["Manufacturer"]="Manufacturer is required";
        }else if(!InputValidator.IsWithinLength(manufacturer, 100)){
            errors["Manufacturer"]="Manufacturer cannot exceed 100 characters.";
        }
        return errors;
    }
}
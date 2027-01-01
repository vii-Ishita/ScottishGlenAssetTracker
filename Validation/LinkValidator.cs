namespace ScottishGlenApp.Validation;
public static class LinkValidator{
    public static Dictionary <string, string> Validate(int assetID, int softwareID){
        var errors = new Dictionary <string, string>();
        if(assetID <=0){
            errors["AssetID"] = "Please select valid hardware";
        }
        if(softwareID <=0){
            errors["SoftwareID"] = "Please select valid software.";
        }
        return errors;
    }
}
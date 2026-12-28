using System.Collections.Generic;
namespace ScottishGlenApp.Validation;
public static class EmployeeValidator{
    public static Dictionary<string, string> Validate( 
        string? firstName,
        string? lastName,
        string? email,
        int departmentID
    ){
        var errors = new Dictionary<string, string>();
        if(!InputValidator.IsRequired(firstName)){
            errors["FirstName"]="First name is required.";
        }
        else if(!InputValidator.IsWithinLength(firstName, 50)){
            errors["FirstName"]="First Name cannot exceed 50 cahracters.";
        }
        if(!InputValidator.IsRequired(lastName)){
            errors["LastName"]= "Last Name is required";
        }else if(!InputValidator.IsWithinLength(lastName, 50)){
            errors["LastName"]="Last name cannot exceed 50 cahracters";
        }
         if(!InputValidator.IsRequired(email)){
            errors["Email"]= "Email address is required";
        }else if(!InputValidator.IsWithinLength(email, 255)){
            errors["Email"]="Email address cannot exceed 255 cahracters";
        }else if(!InputValidator.IsValidEmail(email)){
            errors["Email"] = "Please enter a valid email address.";
        }
        if(departmentID <= 0){
            errors["Department"]="Please select a department";
        }
        return errors;
    }
}
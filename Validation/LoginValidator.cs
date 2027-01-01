namespace ScottishGlenApp.Validation;
public static class LoginValidator{
    public static Dictionary<string, string> Validate(string? email, string? password){
        var errors = new Dictionary<string, string>();
        if(!InputValidator.IsRequired(email)){
            errors["Email"] = "Please enter your email address";
        } else if(!InputValidator.IsWithinLength(email, 255)){
            errors["Email"] = "Email must not exceed 255 characters";

        } else if(!InputValidator.IsValidEmail(email)){
            errors["Email"] = "Please enter a valid email address";
        }
        if(string.IsNullOrEmpty(password)){
            errors["Password"] = "Please enter your password";
        }else if(!InputValidator.IsWithinLength(password, 128)){
            errors["Password"] = "Password must not exceed 128 characters.";
        }
        return errors;
    }
}
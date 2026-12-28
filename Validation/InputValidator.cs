using System;
using System.Net;
using System.Net.Mail;
namespace ScottishGlenApp.Validation;
public static class InputValidator{
    public static bool IsRequired(string? value){
        return !string.IsNullOrWhiteSpace(value);
    }
    public static bool IsWithinLength(string? value, int maxLength){
        return value==null || value.Length <=maxLength;
    }
    public static bool IsValidEmail(string? email){
        if(string.IsNullOrWhiteSpace(email)){
            return false;
        }
        return email.Length <=255 && 
        MailAddress.TryCreate(email, out var address) && address.Address == email;
    }
    public static bool IsValidPurcahseDate(DateTime? purchaseDate){
        return !purchaseDate.HasValue || purchaseDate.Value.Date <= DateTime.Today;
    }
}
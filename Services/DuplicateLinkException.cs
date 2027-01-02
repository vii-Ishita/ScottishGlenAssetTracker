namespace ScottishGlenApp.Services;
public class DuplicateLinkException : InvalidOperationException{
    public DuplicateLinkException():base("This software is already linked to the selected hardware."){
        
    }
}
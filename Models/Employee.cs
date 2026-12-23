namespace ScottishGlenApp.Models
{
    public class Employee{
        public int employeeID {get; set;} = 0;
        public string firstName {get; set;} = string.Empty;
        public string lastName {get; set;} = string.Empty;
        public string email {get; set;} = string.Empty;
        public int departmentID {get; set;} = 0;
        [System.ComponentModel.Browsable(false)]
        public string? passwordHash {get; set;}
        public string FullName => $"{firstName} {lastName}";
    }
    
}
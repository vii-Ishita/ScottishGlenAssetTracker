using System;
using ScottishGlenApp.Models;
using System.Drawing;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;
using ScottishGlenApp.Data;
using ScottishGlenApp.Services;
using System.Linq;
using ScottishGlenApp.Validation;
using ScottishGlenApp;

namespace ScottishGlenApp
{
    public class EditEmployeeForm : Form
    {
        private readonly ScottishGlenDbContext _dbContext;
        private readonly IAccessPolicy _accessPolicy;
        private readonly IAppLogger _logger;
        public EditEmployeeForm(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy, IAppLogger logger)
       {
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
        _logger = logger;
        _accessPolicy.RequireITAdmin();
        Text = "ScottishGlen - Edit Employee Information";
        Size = new Size(900, 700);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Edit Employee Details";
        title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(50, 35);
        title.AutoSize = true;
        Controls.Add(title);
        Label selectEmployeeLabel = new Label();
        selectEmployeeLabel.Text = "Select Employee: ";
        selectEmployeeLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        selectEmployeeLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectEmployeeLabel.Location = new Point(50, 130);
        selectEmployeeLabel.AutoSize = true;
        Controls.Add(selectEmployeeLabel);
        ComboBox employeeComboBox = new ComboBox();
        employeeComboBox.Location = new Point(220, 125);
        employeeComboBox.Size = new Size(350,30);
        employeeComboBox.Font = new Font("Segoe UI", 11);
        employeeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(employeeComboBox);
        var employees = _dbContext.Employees
            .AsNoTracking()
            .OrderBy(e => e.firstName)
            .ThenBy(e => e.lastName)
            .Select(e => new Employee{
                employeeID = e.employeeID,
                firstName = e.firstName,
                lastName = e.lastName,
                email = e.email,
                departmentID = e.departmentID
            })
            .ToList();
        employeeComboBox.DataSource = employees;
        employeeComboBox.DisplayMember = "FullName";
        employeeComboBox.ValueMember = "employeeID";
        employeeComboBox.SelectedIndex = -1;
        Label firstNameLabel = new Label();
        firstNameLabel.Text = "First Name:";
        firstNameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        firstNameLabel.ForeColor = Color.FromArgb(25, 40, 65);
        firstNameLabel.Location = new Point(50, 190);
        firstNameLabel.AutoSize = true;
        Controls.Add(firstNameLabel);
        TextBox firstNameTextBox = new TextBox();
        firstNameTextBox.Font = new Font("Segoe UI", 11);
        firstNameTextBox.Location = new Point(220,185);
        firstNameTextBox.Size = new Size(350, 30);
        Controls.Add(firstNameTextBox);
        Label lastNameLabel = new Label();
        lastNameLabel.Text = "Last Name:";
        lastNameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lastNameLabel.ForeColor = Color.FromArgb(25, 40, 65);
        lastNameLabel.Location = new Point(50, 250);
        lastNameLabel.AutoSize = true;
        Controls.Add(lastNameLabel);
        TextBox lastNameTextBox = new TextBox();
        lastNameTextBox.Font = new Font("Segoe UI", 11);
        lastNameTextBox.Location = new Point(220,245);
        lastNameTextBox.Size = new Size(350, 30);
        Controls.Add(lastNameTextBox);
        Label emailLabel = new Label();
        emailLabel.Text = "Email Address:";
        emailLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(25, 40, 65);
        emailLabel.Location = new Point(50, 310);
        emailLabel.AutoSize = true;
        Controls.Add(emailLabel);
        TextBox emailTextBox = new TextBox();
        emailTextBox.Font = new Font("Segoe UI", 11);
        emailTextBox.Location = new Point(220,305);
        emailTextBox.Size = new Size(350, 30);
        Controls.Add(emailTextBox);
        Label departmentLabel = new Label();
        departmentLabel.Text = "Department:";
        departmentLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        departmentLabel.ForeColor = Color.FromArgb(25, 40, 65);
        departmentLabel.Location = new Point(50, 370);
        departmentLabel.AutoSize = true;
        Controls.Add(departmentLabel);
        ComboBox departmentComboBox = new ComboBox();
        departmentComboBox.Font = new Font("Segoe UI", 11);
        departmentComboBox.Location = new Point(220, 365);
        departmentComboBox.Size = new Size(350, 30);
        departmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(departmentComboBox);
        var departments = _dbContext.Departments
            .OrderBy(d=>d.departmentName)
            .ToList();
        departmentComboBox.DataSource = departments;
        departmentComboBox.DisplayMember = "departmentName";
        departmentComboBox.ValueMember = "departmentID";
        departmentComboBox.SelectedIndex = -1;
        ErrorProvider errorProvider= new ErrorProvider();
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed +=(sender, e)=> errorProvider.Dispose();
        employeeComboBox.SelectedIndexChanged += (sender, e)=>{
            errorProvider.Clear();
            if(employeeComboBox.SelectedItem is Employee selectedEmployee){
                firstNameTextBox.Text = selectedEmployee.firstName;
                lastNameTextBox.Text = selectedEmployee.lastName;
                emailTextBox.Text = selectedEmployee.email;
                departmentComboBox.SelectedValue = selectedEmployee.departmentID;
            }else{
                firstNameTextBox.Clear();
                lastNameTextBox.Clear();
                emailTextBox.Clear();
                departmentComboBox.SelectedIndex = -1;

            }
        };
       
        Button saveButton = new Button();
        saveButton.Text = "Save Changes";
        saveButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.BackColor = Color.FromArgb(25,40,65);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.Location = new Point(220, 450);
        saveButton.Size = new Size(180, 45);
        saveButton.Cursor = Cursors.Hand;
        Controls.Add(saveButton);
        saveButton.Click += (sender, e)=>
        {
            if(!_accessPolicy.IsITAdmin){
            MessageBox.Show("You do not have permission to perform this action.",
            "Access Denied",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            return;
            }
            errorProvider.Clear();
            if(employeeComboBox.SelectedItem is not Employee selectedEmployee){
                errorProvider.SetError(employeeComboBox,
                "Please select an employee.");
                return;
            }
           string firstName = firstNameTextBox.Text.Trim();
           string lastName = lastNameTextBox.Text.Trim();
           string email = emailTextBox.Text.Trim();
           int departmentID = departmentComboBox.SelectedValue  
                is int selectedID ? selectedID : 0;
            var errors = EmployeeValidator.Validate(
                firstName, lastName, email, departmentID            
                );
            if(errors.TryGetValue("FirstName", out var firstNameError))
                errorProvider.SetError(firstNameTextBox, firstNameError);
            if(errors.TryGetValue("LastName", out var lastNameError))
                errorProvider.SetError(lastNameTextBox, lastNameError);
            if(errors.TryGetValue("Email", out var emailError))
                errorProvider.SetError(emailTextBox, emailError);
            if(errors.TryGetValue("Department", out var departmentError))
                errorProvider.SetError(departmentComboBox, departmentError);
            if (errors.Count>0){
                return;
            }
            if (selectedEmployee.employeeID == _accessPolicy.CurrentEmployeeID && departmentID !=selectedEmployee.departmentID){
                MessageBox.Show("You cannot change your own department while signed in.",
                "Action Restricted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            try{
                if(_dbContext.Employees.Any(e=> e.email == email && e.employeeID != selectedEmployee.employeeID)){
                    errorProvider.SetError(emailTextBox, "An emloyee with this email already exists");
                    return;
                }
                if(! _dbContext.Departments.Any(d=>d.departmentID == departmentID)){
                    errorProvider.SetError(departmentComboBox, "Please select a valid department.");
                    return;
                }
                int updatedRows = _dbContext.Employees 
                    .Where(e=> e.employeeID == selectedEmployee.employeeID)
                    .ExecuteUpdate(setters => setters
                        .SetProperty( e => e.firstName, firstName)
                        .SetProperty(e => e.lastName, lastName)
                        .SetProperty(e => e.email, email)
                        .SetProperty(e => e.departmentID, departmentID));
                if (updatedRows == 0){
                    MessageBox.Show("The selected employee could not be found.");
                    return;
                }

                MessageBox.Show(
                    "Employee updates successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                Close();
            }
            catch (Exception ex){
                MessageBox.Show(
                    "Unable to update employee.Please try again or contact IT support. ",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error

                );
            }
        };

    }
    }
}
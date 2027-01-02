using System.Management;
using System.Net;
using System.Net.Sockets;
using ScottishGlenApp.Data;
using ScottishGlenApp.Services;
using ScottishGlenApp.Models;
using ScottishGlenApp.Validation;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace ScottishGlenApp;

public partial class AddEmployeeForm : Form
{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAccessPolicy _accessPolicy;
    private readonly IAppLogger _logger;
    public AddEmployeeForm(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy, IAppLogger logger)
    {

        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
        _logger = logger;
        _accessPolicy.RequireITAdmin();
        Text = "ScottishGlen - Add Employee";
        Size = new Size(750, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Add New Employee";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label firstNameLabel = new Label();
        firstNameLabel.Text = "First Name:";
        firstNameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        firstNameLabel.ForeColor = Color.FromArgb(25, 40, 65);
        firstNameLabel.Location = new Point(50, 130);
        firstNameLabel.AutoSize = true;
        Controls.Add(firstNameLabel);
        TextBox firstNameTextBox = new TextBox();
        firstNameTextBox.Font = new Font("Segoe UI", 11);
        firstNameTextBox.Location = new Point(220,125);
        firstNameTextBox.Size = new Size(350, 30);
        Controls.Add(firstNameTextBox);
        Label lastNameLabel = new Label();
        lastNameLabel.Text = "Last Name:";
        lastNameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lastNameLabel.ForeColor = Color.FromArgb(25, 40, 65);
        lastNameLabel.Location = new Point(50, 190);
        lastNameLabel.AutoSize = true;
        Controls.Add(lastNameLabel);
        TextBox lastNameTextBox = new TextBox();
        lastNameTextBox.Font = new Font("Segoe UI", 11);
        lastNameTextBox.Location = new Point(220,185);
        lastNameTextBox.Size = new Size(350, 30);
        Controls.Add(lastNameTextBox);
        Label emailLabel = new Label();
        emailLabel.Text = "Email Address:";
        emailLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(25, 40, 65);
        emailLabel.Location = new Point(50, 250);
        emailLabel.AutoSize = true;
        Controls.Add(emailLabel);
        TextBox emailTextBox = new TextBox();
        emailTextBox.Font = new Font("Segoe UI", 11);
        emailTextBox.Location = new Point(220,245);
        emailTextBox.Size = new Size(350, 30);
        Controls.Add(emailTextBox);
        Label departmentLabel = new Label();
        departmentLabel.Text = "Department:";
        departmentLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        departmentLabel.ForeColor = Color.FromArgb(25, 40, 65);
        departmentLabel.Location = new Point(50, 310);
        departmentLabel.AutoSize = true;
        Controls.Add(departmentLabel);
        ComboBox departmentComboBox = new ComboBox();
        departmentComboBox.Font = new Font("Segoe UI", 11);
        departmentComboBox.Location = new Point(220, 305);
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
        Button saveEmployeeButton = new Button();
        saveEmployeeButton.Text = "Save Employee";
        saveEmployeeButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        saveEmployeeButton.ForeColor = Color.White;
        saveEmployeeButton.BackColor = Color.FromArgb(25, 40, 65);
        saveEmployeeButton.FlatStyle = FlatStyle.Flat;
        saveEmployeeButton.FlatAppearance.BorderSize = 0;
        saveEmployeeButton.Size = new Size(180, 45);
        saveEmployeeButton.Cursor = Cursors.Hand;
        saveEmployeeButton.Location = new Point (220, 390);
        Controls.Add(saveEmployeeButton);
        ErrorProvider errorProvider = new ErrorProvider();
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed += (sender, e) => errorProvider.Dispose();
        saveEmployeeButton.Click += (sender, e)=>
        {   if(!_accessPolicy.IsITAdmin){
            MessageBox.Show("You do not have permission to perform this action.",
            "Access Denied",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            return;
        }
           string firstName = firstNameTextBox.Text.Trim();
           string lastName = lastNameTextBox.Text.Trim();
           string email = emailTextBox.Text.Trim();
           errorProvider.Clear();
           int departmentID = departmentComboBox.SelectedValue  
                is int selectedID ? selectedID:0;
            var errors = EmployeeValidator.Validate(firstName, lastName, email, departmentID);
            if(errors.TryGetValue("FirstName", out var firstNameError))
                errorProvider.SetError(firstNameTextBox, firstNameError);
            if(errors.TryGetValue("LastName", out var lastNameError))
                errorProvider.SetError(lastNameTextBox, lastNameError);
            if(errors.TryGetValue("Email", out var emailError))
                errorProvider.SetError(emailTextBox, emailError);
            if(errors.TryGetValue("Department", out var departmentError))
                errorProvider.SetError(departmentComboBox, departmentError);
                if(errors.Count >0){
                    return;
                }
                Employee employee = new Employee{
                    firstName = firstName,
                    lastName = lastName,
                    email = email,
                    departmentID = departmentID};
                try{
                    if(_dbContext.Employees.Any(e=>e.email == email)){
                        errorProvider.SetError(
                            emailTextBox, "An employee with this email already exists."
                        );
                        return;
                    }
                    if(!_dbContext.Departments.Any(d=>d.departmentID == departmentID)){
                        errorProvider.SetError(departmentComboBox,
                        "Please select a valid department.");
                        return;
                    }
                _dbContext.Employees.Add(employee);
                _dbContext.SaveChanges();
                MessageBox.Show("Employee added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex){
                _dbContext.Entry(employee).State = EntityState.Detached;
                MessageBox.Show(
                    "Unable to save employee.Please try again or contact IT support. ",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error

                );
            }

        };

    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Data;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp;
using ScottishGlenApp.Services;
using System.Linq;

public class DeleteEmployeeForm : Form{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAccessPolicy _accessPolicy;
    private readonly IAppLogger _logger;
    public DeleteEmployeeForm(ScottishGlenDbContext dbContext, IAccessPolicy accessPolicy, IAppLogger logger)
    {
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
        _logger = logger;
        _accessPolicy.RequireITAdmin();
        Text = "ScottishGlen - Delete Employee";
        Size = new Size(900, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Label title = new Label();
        title.Text = "Delete Employee";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(40, 30);
        title.AutoSize = true;
        Controls.Add(title);
        Label selectEmployeeLabel = new Label();
        selectEmployeeLabel.Text = "Select an Employee";
        selectEmployeeLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        selectEmployeeLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectEmployeeLabel.Location = new Point(40, 110);
        selectEmployeeLabel.AutoSize = true;
        Controls.Add(selectEmployeeLabel);
        ComboBox employeeDropdown = new ComboBox();
        employeeDropdown.Location = new Point(40, 145);
        employeeDropdown.Size = new Size(500,35);
        employeeDropdown.Font = new Font("Segoe UI", 11);
        employeeDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(employeeDropdown);
        var employees = _dbContext.Employees
            .OrderBy(e=>e.employeeID)
            .Select(e=>new
            {
                EmployeeID = e.employeeID,
                DisplayName = e.employeeID + "-" + e.lastName
            })
            .ToList();
        employeeDropdown.DataSource = employees;
        employeeDropdown.DisplayMember = "DisplayName";
        employeeDropdown.ValueMember = "EmployeeID";
        employeeDropdown.SelectedIndex = -1;
        Button deleteButton = new Button();
        deleteButton.Text = "DeleteEmployee";
        deleteButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        deleteButton.ForeColor = Color.White;
        deleteButton.BackColor = Color.FromArgb(190,45,55);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.Location = new Point(40, 230);
        deleteButton.Size = new Size(200, 50);
        deleteButton.Cursor = Cursors.Hand;
        Controls.Add(deleteButton);
        deleteButton.Click += (sender, e)=>
        {
            if(!accessPolicy.IsITAdmin){
            MessageBox.Show("You do not have permission to perform this action.",
            "Access Denied",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            return;
            }
            if(employeeDropdown.SelectedValue is not int selectedEmployeeID){
                MessageBox.Show("Please select an employee to delete.");
                return;
            }
            if(selectedEmployeeID == _accessPolicy.CurrentEmployeeID){
                MessageBox.Show("You cannot delete your own account while signed in",
                "Action Restricted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            var employee = _dbContext.Employees
                .Where(e => e.employeeID == selectedEmployeeID)
                .Select(e=> new{
                    e.employeeID,
                    e.firstName,
                    e.lastName
                })
                .FirstOrDefault();
            if(employee == null){
                MessageBox.Show("The selected employee could not be found");
                return;
            }
            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to delete {employee.firstName} {employee.lastName} (ID:{employee.employeeID})?",
                "Confirm Employee Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );
            if(confirmation != DialogResult.Yes){
                return;
            }
             try{
                if (_dbContext.Assets.Any(a=>a.employeeID == selectedEmployeeID)){
                    MessageBox.Show(
                        "This employee has assigned assets. Please reassign their assets before deleting them.",
                        "Deletion Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                int deletedRows = _dbContext.Employees
                    .Where(e => e.employeeID == selectedEmployeeID)
                    .ExecuteDelete();
                if(deletedRows == 0){
                    MessageBox.Show("The selected employee could not be found.");
                    return;
                }
                MessageBox.Show(
                    "Employee deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                DialogResult =DialogResult.OK;
                Close();
            }
            catch (Exception ex){
                MessageBox.Show(
                    "Unable to delete employee. Please try again or contact IT support",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error

                );
            }
        };
    }   
}
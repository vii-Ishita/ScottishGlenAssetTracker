using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Services;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Models;
namespace ScottishGlenApp;

public class EditSoftwareForm : Form{
    private readonly ISoftwareService _softwareService;
    public EditSoftwareForm(ISoftwareService softwareService)
    {
        _softwareService = softwareService;
        Text = "ScottishGlen - Edit Software";
        ClientSize = new Size(750, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Edit Software";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label selectSoftwareLabel = new Label();
        selectSoftwareLabel.Text = "Select Software: ";
        selectSoftwareLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        selectSoftwareLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectSoftwareLabel.Location = new Point(30, 100);
        selectSoftwareLabel.AutoSize = true;
        Controls.Add(selectSoftwareLabel);
        ComboBox softwareDropdown = new ComboBox();
        softwareDropdown.Location = new Point(220, 100);
        softwareDropdown.Width = 400;
        softwareDropdown.Font = new Font("Segoe UI", 10);
        softwareDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(softwareDropdown);
        var softwareList = _softwareService.GetAllSoftware()
            .Select (s=>new
            {
                SoftwareID = s.softwareID,
                DisplayName = $"{s.softwareID} - {s.softwareName} ({s.version})"
            })
            .ToList();
        softwareDropdown.DataSource = softwareList;
        softwareDropdown.DisplayMember = "DisplayName";
        softwareDropdown.ValueMember = "SoftwareID";
        softwareDropdown.SelectedIndex = -1;
        Label softwareNameLabel = new Label();
        softwareNameLabel.Text = "Software Name";
        softwareNameLabel.Location = new Point(30, 160);
        Controls.Add(softwareNameLabel);
        TextBox softwareNameTextBox = new TextBox();
        softwareNameTextBox.Location = new Point(220, 160);
        softwareNameTextBox.Width = 400;
        softwareNameTextBox.MaxLength= 150;
        softwareNameTextBox.Enabled = false;
        Controls.Add(softwareNameTextBox);
        Label versionLabel = new Label();
        versionLabel.Text = "Version: ";
        versionLabel.Location = new Point(30, 220);
        Controls.Add(versionLabel);
        TextBox versionTextBox = new TextBox();
        versionTextBox.Location = new Point(220, 220);
        versionTextBox.Width = 400;
        versionTextBox.MaxLength = 100;
        versionTextBox.Enabled = false;
        Controls.Add(versionTextBox);
        Label manufacturerLabel = new Label();
        manufacturerLabel.Text = "Manufacturer: ";
        manufacturerLabel.Location = new Point(30, 280);
        Controls.Add(manufacturerLabel);
        TextBox manufacturerTextBox = new TextBox();
        manufacturerTextBox.Location = new Point(220, 280);
        manufacturerTextBox.Width = 400;
        manufacturerTextBox.MaxLength = 100;
        manufacturerTextBox.Enabled = false;
        Controls.Add(manufacturerTextBox);
        foreach(Control control in Controls){
            if (control is Label label && control != title){
                label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(25,40,65);
                label.AutoSize=true;
            }
        }
        softwareDropdown.SelectedIndexChanged +=(sender, e) =>
        {
            softwareNameTextBox.Clear();
            versionTextBox.Clear();
            manufacturerTextBox.Clear();
            softwareNameTextBox.Enabled = false;
            versionTextBox.Enabled = false;
            manufacturerTextBox.Enabled = false;
            if (softwareDropdown.SelectedValue is int selectedSoftwareID){
                var selectedSoftware = _softwareService.GetSoftwareById(selectedSoftwareID);
                if(selectedSoftware == null){
                    MessageBox.Show(
                        "The selected software could not be found.",
                        "Software not found.",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                softwareNameTextBox.Text = selectedSoftware.softwareName;
                versionTextBox.Text = selectedSoftware.version;
                manufacturerTextBox.Text = selectedSoftware.manufacturer;
                softwareNameTextBox.Enabled = true;
                versionTextBox.Enabled=true;
                manufacturerTextBox.Enabled = true;
            }
        };
        Button saveButton = new Button();
        saveButton.Text = "Save Changes";
        saveButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.BackColor = Color.FromArgb(25,40,65);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.Location = new Point(220, 350);
        saveButton.Size = new Size(200, 50);
        saveButton.Cursor = Cursors.Hand;
        Controls.Add(saveButton);
        saveButton.Click += (sender, e)=>
        {
            if(softwareDropdown.SelectedValue is not int selectedSoftwareID){
                MessageBox.Show("Please select a software to edit.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                return;
            }
            string softwareName = softwareNameTextBox.Text.Trim();
            string version = versionTextBox.Text.Trim();
            string manufacturer = manufacturerTextBox.Text.Trim();
            if(string.IsNullOrWhiteSpace(softwareName)|| string.IsNullOrWhiteSpace(version)||string.IsNullOrWhiteSpace(manufacturer)){
                MessageBox.Show("Please complete all software details.",
                "Validation error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            if(softwareName.Length > 150|| version.Length >100|| manufacturer.Length>100){
                MessageBox.Show(
                    "Software details exceed the permitted length.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (softwareName.Equals("Unknown", StringComparison.OrdinalIgnoreCase)|| version.Equals("Unknown", StringComparison.OrdinalIgnoreCase)|| manufacturer.Equals("Unknown", StringComparison.OrdinalIgnoreCase)){
                MessageBox.Show(
                    "Please enter valid software details",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            Software updatedSoftware = new Software{
                softwareID = selectedSoftwareID,
                softwareName = softwareName,
                version = version,
                manufacturer = manufacturer
            };
            try{
                _softwareService.UpdateSoftware(updatedSoftware);
                MessageBox.Show($"Software updated successfully! Software ID: {selectedSoftwareID}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                this.Close();
            }
            catch(DbUpdateException){
                MessageBox.Show(
                    "Unable to update software. Please check your deatils and try again.",
                    "Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }
            catch (InvalidOperationException){
                MessageBox.Show(
                    "The selected software could not be updated. Please refresh and try again.",
                    "Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            };

    }
}
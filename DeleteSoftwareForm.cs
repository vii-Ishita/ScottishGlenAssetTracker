using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Services;
using Microsoft.EntityFrameworkCore;
namespace ScottishGlenApp;

public class DeleteSoftwareForm : Form{
    private readonly ISoftwareService _softwareService;
    private readonly IAppLogger _logger;
    public DeleteSoftwareForm(ISoftwareService softwareService, IAppLogger logger)
    {
        _softwareService = softwareService;
        _logger = logger;
        Text = "ScottishGlen - Delete Software";
        ClientSize = new Size(750, 300);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Delete Software";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label selectSoftwareLabel = new Label();
        selectSoftwareLabel.Text = "Select Software";
        selectSoftwareLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        selectSoftwareLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectSoftwareLabel.Location = new Point(30, 117);
        selectSoftwareLabel.AutoSize = true;
        Controls.Add(selectSoftwareLabel);
        ComboBox softwareDropdown = new ComboBox();
        softwareDropdown.Location = new Point(220, 120);
        softwareDropdown.Width = 400;
        softwareDropdown.Font = new Font("Segoe UI", 10);
        softwareDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(softwareDropdown);
        var softwareList = _softwareService.GetAllSoftware()
            .Select(s=>new
            {
                SoftwareID = s.softwareID,
                DisplayName = $"{s.softwareID} - {s.softwareName} ({s.version})"
            })
            .ToList();
        softwareDropdown.DataSource = softwareList;
        softwareDropdown.DisplayMember = "DisplayName";
        softwareDropdown.ValueMember = "SoftwareID";
        softwareDropdown.SelectedIndex = -1;
        Button deleteButton = new Button();
        deleteButton.Text = "Delete Software";
        deleteButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        deleteButton.ForeColor = Color.White;
        deleteButton.BackColor = Color.FromArgb(190,45,55);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.Location = new Point(320, 185);
        deleteButton.Size = new Size(200, 50);
        deleteButton.Cursor = Cursors.Hand;
        Controls.Add(deleteButton);
        deleteButton.Click += (sender, e)=>
        {
            if(softwareDropdown.SelectedValue is not int selectedSoftwareID){
                MessageBox.Show("Please select an software to delete.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            var software = _softwareService.GetSoftwareById(selectedSoftwareID);
            if(software == null){
                MessageBox.Show("The selected software could not be found",
                "Software Not Found",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to permanently delete" + 
                $"{software.softwareID} - {software.softwareName} " + 
                $"({software.version})?\n\n" + "All associated hardware installation links will also be removed.\n"+
                "The hardware records themselves will not be deleted.\n\n" + "This action cannot be undone.",
                "Confirm Software Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );
            if(confirmation != DialogResult.Yes){
                return;
            }
             try{
                _softwareService.DeleteSoftware(selectedSoftwareID);
                MessageBox.Show(
                    $"Software deleted successfully! Software ID: {selectedSoftwareID}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                DialogResult =DialogResult.OK;
                Close();
            }
            catch (DbUpdateException ex){
                _logger.LogError("DeleteSoftware", ex);
                MessageBox.Show(
                    "Unable to delete software. Please try again or contact your IT administrator. ",
                    "Deletion Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error

                );
            }
            catch (InvalidOperationException ex){
                _logger.LogError("DeleteSoftware", ex);
                MessageBox.Show(
                    "The selected software could not be deleted. Please refresh and try again.",
                    "Deletion Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        };
    }   
}
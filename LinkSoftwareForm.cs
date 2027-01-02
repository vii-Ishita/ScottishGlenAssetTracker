using System;
using System.Drawing;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;
using ScottishGlenApp.Services;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp;

public class LinkSoftwareForm : Form{
    private readonly IAssetService _assetService;
    private readonly ISoftwareService _softwareService;
    private readonly IAssetSoftwareService _assetSoftwareService;
    private readonly IAppLogger _logger;
    public LinkSoftwareForm(IAssetService assetService, ISoftwareService softwareService,IAssetSoftwareService AssetSoftwareService, IAppLogger logger)
    {
        _assetService = assetService;
        _softwareService = softwareService;
        _logger = logger;
        _assetSoftwareService = AssetSoftwareService;
        Text = "ScottishGlen - Link Software";
        ClientSize = new Size(750, 350);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Link Software to Hardware";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label hardwareLabel = new Label();
        hardwareLabel.Text = "Select Hardware: ";
        hardwareLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        hardwareLabel.ForeColor = Color.FromArgb(25, 40, 65);
        hardwareLabel.Location = new Point(30, 117);
        hardwareLabel.AutoSize = true;
        Controls.Add(hardwareLabel);
        ComboBox hardwareDropdown = new ComboBox();
        hardwareDropdown.Location = new Point(220, 110);
        hardwareDropdown.Width = 450;
        hardwareDropdown.Font = new Font("Segoe UI", 10);
        hardwareDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(hardwareDropdown);
        var hardwareList = _assetService.GetAllAssets()
            .Select(a=> new{
                AssetID = a.assetID,
                DisplayName = $"{a.assetID} - {a.systemName} ({a.model})"
            })
            .ToList();
        hardwareDropdown.DisplayMember = "DisplayName";
        hardwareDropdown.ValueMember = "AssetID";
        hardwareDropdown.DataSource = hardwareList;
        hardwareDropdown.SelectedIndex = -1;
        Label softwareLabel = new Label();
        softwareLabel.Text = "Select Software: ";
        softwareLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        softwareLabel.ForeColor = Color.FromArgb(25, 40, 65);
        softwareLabel.Location = new Point(30, 182);
        softwareLabel.AutoSize = true;
        Controls.Add(softwareLabel);
        ComboBox softwareDropdown = new ComboBox();
        softwareDropdown.Location = new Point(220, 175);
        softwareDropdown.Width = 450;
        softwareDropdown.Font = new Font("Segoe UI", 10);
        softwareDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(softwareDropdown);
        var softwareList = _softwareService.GetAllSoftware()
            .Select(s=> new{
                SoftwareID = s.softwareID,
                DisplayName = $"{s.softwareID} - {s.softwareName} ({s.version})"
            })
            .ToList();
        softwareDropdown.DisplayMember = "DisplayName";
        softwareDropdown.ValueMember = "SoftwareID";
        softwareDropdown.DataSource = softwareList;
        softwareDropdown.SelectedIndex = -1;
        Button linkButton = new Button();
        linkButton.Text = "Link Software";
        linkButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        linkButton.ForeColor = Color.White;
        linkButton.BackColor = Color.FromArgb(25,40,65);
        linkButton.FlatStyle = FlatStyle.Flat;
        linkButton.FlatAppearance.BorderSize = 0;
        linkButton.Location = new Point(335, 250);
        linkButton.Size = new Size(200, 50);
        linkButton.Cursor = Cursors.Hand;
        Controls.Add(linkButton);
        ErrorProvider errorProvider = new ErrorProvider();
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed += (sender, e) => errorProvider.Dispose();
        hardwareDropdown.SelectedIndexChanged += (sender, e) =>{
            errorProvider.SetError(hardwareDropdown, "");

        };
        softwareDropdown.SelectedIndexChanged += (sender, e) =>{
            errorProvider.SetError(softwareDropdown, "");
        };
        linkButton.Click += (sender, e)=>
        {
            errorProvider.Clear();
            int assetID = hardwareDropdown.SelectedValue is int selectedAssetID ? selectedAssetID : 0;
            int softwareID = softwareDropdown.SelectedValue is int selectedSoftwareID ? selectedSoftwareID : 0;
            var errors = LinkValidator.Validate(assetID, softwareID);
            foreach (var error in errors){
                Control? control = error.Key switch{
                    "AssetID" => hardwareDropdown,
                    "SoftwareID" => softwareDropdown,
                    _ =>null
                };
                if (control !=null){
                    errorProvider.SetError(control, error.Value);
                }
            }
            if(errors.Count >0){
                return;
            }
             try{
                DateTime linkDate = _assetSoftwareService.CreateLink(assetID, softwareID);
                MessageBox.Show(
                    $"Software linked successfully!\n\n"+
                    $"Hardware ID: {assetID}\n" +
                    $"Software ID: {softwareID}\n" +
                    $"Link Date: {linkDate:dd/MM/yyyy}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                Close();
            }
            catch (DuplicateLinkException){
               errorProvider.SetError(
                softwareDropdown, "This software is already linked to the selected hardware."
                );
            }
            catch (DbUpdateException ex){
                _logger.LogError("CreateSoftwareLink", ex);
                MessageBox.Show(
                    "Unable to save the software link. Please refresh and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch(ArgumentException){
                MessageBox.Show("Please check the updated asset details and selected employee.",
                "Validation Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }
            catch(UnauthorizedAccessException){
                MessageBox.Show("You do not have permission to perform this action.",
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }
        };
    }   
}

using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Services;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp;

public class DeleteAssetForm : Form{
    private readonly IAssetService _assetService;
    private readonly IAppLogger _logger;
    public DeleteAssetForm(IAssetService assetService, IAppLogger logger)
    {
        _assetService = assetService;
        _logger = logger;
        Text = "ScottishGlen - Delete Asset";
        Size = new Size(900, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Label title = new Label();
        title.Text = "Delete Asset";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(40, 30);
        title.AutoSize = true;
        Controls.Add(title);
        Label selectAssetLabel = new Label();
        selectAssetLabel.Text = "Select an Asset";
        selectAssetLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        selectAssetLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectAssetLabel.Location = new Point(40, 110);
        selectAssetLabel.AutoSize = true;
        Controls.Add(selectAssetLabel);
        ComboBox assetDropdown = new ComboBox();
        assetDropdown.Location = new Point(40, 145);
        assetDropdown.Size = new Size(500,35);
        assetDropdown.Font = new Font("Segoe UI", 11);
        assetDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(assetDropdown);
        var assets = _assetService.GetAllAssets()
            .OrderBy(a=>a.assetID)
            .Select(a=>new
            {
                AssetID = a.assetID,
                DisplayName = a.assetID + "-" + a.systemName
            })
            .ToList();
        assetDropdown.DataSource = assets;
        assetDropdown.DisplayMember = "DisplayName";
        assetDropdown.ValueMember = "AssetID";
        assetDropdown.SelectedIndex = -1;
        Button deleteButton = new Button();
        deleteButton.Text = "Delete Asset";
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
            if(assetDropdown.SelectedValue is not int selectedAssetID){
                MessageBox.Show("Please select an asset to delete.");
                return;
            }
            var asset = _assetService.GetAssetById(selectedAssetID);
            if(asset == null){
                MessageBox.Show("The selected asset could not be found");
                return;
            }
            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to permanenetly delete"+ $"{asset.assetID}-{asset.systemName}?\n\n" +
                "All associated software installation links will also be removed.\n"+
                "The software records themselves will not be deleted.\n\n" +
                "This action cannot be undone.",
                "Confirm Asset Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );
            if(confirmation != DialogResult.Yes){
                return;
            }
             try{
                _assetService.DeleteAsset(selectedAssetID);
                MessageBox.Show(
                    "Asset deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                DialogResult =DialogResult.OK;
                Close();
            }
            catch (DbUpdateException ex){
                _logger.LogError("DeleteAsset", ex);
                MessageBox.Show(
                    "Unable to delete asset. Please try again or contact your IT administrator.",
                    "Deletion Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error

                );
            }
            catch (InvalidOperationException ex){
                _logger.LogError("DeleteAsset", ex);
                MessageBox.Show(
                    "The selected asset could not be deleted. Please refresh and try again.",
                    "Deletion Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        };
    }   
}
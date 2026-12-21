using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ScottishGlenApp.Services;
namespace ScottishGlenApp;
public class ViewLinksForm:Form{
    private readonly IAssetService _assetService;
    private readonly ISoftwareService _softwareService;
    private readonly IAssetSoftwareService _assetSoftwareService;
    private readonly ComboBox selectionDropdown = new ComboBox();
    private readonly DataGridView resultsGrid = new DataGridView();
    private readonly Label selectionLabel = new Label();
    private readonly Label statusLabel = new Label();
    private readonly RadioButton hardwareRadio = new RadioButton();
    private readonly RadioButton softwareRadio = new RadioButton();

    public ViewLinksForm(IAssetService assetService, ISoftwareService softwareService, IAssetSoftwareService assetSoftwareService)
    {
        _assetService = assetService;
        _softwareService = softwareService;
        _assetSoftwareService = assetSoftwareService;
        Text = "ScottishGlen - View Installation Links";
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(800,550);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Label title = new Label();
        title.Text = "View Installation Links";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        hardwareRadio.Text = "By Hardware";
        hardwareRadio.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        hardwareRadio.Location = new Point(35, 95);
        hardwareRadio.AutoSize = true;
        hardwareRadio.Checked = true;
        Controls.Add(hardwareRadio);
        softwareRadio.Text = "By Software";
        softwareRadio.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        softwareRadio.Location = new Point(230, 95);
        softwareRadio.AutoSize = true;
        Controls.Add(softwareRadio);
        selectionLabel.Text = "Select Hardware:";
        selectionLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        selectionLabel.ForeColor = Color.FromArgb(25, 40, 65);
        selectionLabel.Location = new Point(35, 157);
        selectionLabel.AutoSize = true;
        Controls.Add(selectionLabel);
        selectionDropdown.Font = new Font("Segoe UI", 10);
        selectionDropdown.Location = new Point(230, 150);
        selectionDropdown.Width = 550;
        selectionDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(selectionDropdown);
        resultsGrid.Location = new Point(35, 215);
        resultsGrid.Size = new Size(1030, 350);
        resultsGrid.BackgroundColor = Color.White;
        resultsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        resultsGrid.ReadOnly = true;
        resultsGrid.AllowUserToAddRows = false;
        resultsGrid.AllowUserToDeleteRows = false;
        resultsGrid.RowHeadersVisible = false;
        resultsGrid.AllowUserToResizeRows = false;
        resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        resultsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        resultsGrid.MultiSelect = false;
        resultsGrid.Font = new Font("Segoe UI", 10);
        Controls.Add(resultsGrid);
        statusLabel.Text = "Select a record to view installation links.";
        statusLabel.Font = new Font("Segoe UI", 10);
        statusLabel.ForeColor = Color.FromArgb(25, 40, 65);
        statusLabel.Location = new Point(35, 590);
        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(statusLabel);
        hardwareRadio.CheckedChanged += (sender, e) =>
        {
            if(hardwareRadio.Checked)
            LoadSelectionOptions();
        };
        softwareRadio.CheckedChanged += (sender, e) =>
        {
            if(softwareRadio.Checked)
            LoadSelectionOptions();
        };
        selectionDropdown.SelectionChangeCommitted += (sender, e) =>
        {
            LoadLinkedRecords();
           
        };
         LoadSelectionOptions();
    }
    private void LoadSelectionOptions(){
        selectionDropdown.DataSource = null;
        resultsGrid.DataSource = null;
        statusLabel.Text = "Select a record to view installation links.";
        if(hardwareRadio.Checked){
            selectionLabel.Text = "Select Hardware:";
            var hardwareList = _assetService.GetAllAssets()
                .Select(a => new{
                    ID = a.assetID,
                    DisplayName = $"{a.assetID} - {a.systemName} ({a.model})"
                })
                .ToList();
            selectionDropdown.DisplayMember = "DisplayName";
            selectionDropdown.ValueMember = "ID";
            selectionDropdown.DataSource = hardwareList;
        } else{
            selectionLabel.Text = "Select Software:";
            var softwareList = _softwareService.GetAllSoftware()
                .Select(s=>new{
                    ID = s.softwareID,
                    DisplayName =$"{s.softwareID} - {s.softwareName} ({s.version})"
                })
                .ToList();
            selectionDropdown.DisplayMember = "DisplayName";
            selectionDropdown.ValueMember = "ID";
            selectionDropdown.DataSource = softwareList;
        }
        selectionDropdown.SelectedIndex = -1;
    }
    private void LoadLinkedRecords(){
        if (selectionDropdown.SelectedValue is not int selectedID)
        return;
        if (hardwareRadio.Checked){
            resultsGrid.DataSource = _assetSoftwareService.GetSoftwareForAsset(selectedID);
        }
        else{
            resultsGrid.DataSource = _assetSoftwareService.GetHardwareForSoftware(selectedID);
        }
        if(resultsGrid.Columns.Contains("LinkDate")){
            resultsGrid.Columns["LinkDate"].HeaderText = "Link Date";
            resultsGrid.Columns["LinkDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

        }
        if (resultsGrid.Rows.Count==0){
            statusLabel.Text = "No installation links found.";
        }else{
            statusLabel.Text = $"Linked records found: {resultsGrid.Rows.Count}";
        }
    }
}

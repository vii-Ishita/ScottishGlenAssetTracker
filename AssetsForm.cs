using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Services;
namespace ScottishGlenApp;

public class AssetsForm : Form{
    private readonly IAssetService _assetService;
    public AssetsForm(IAssetService assetService, IAccessPolicy accessPolicy)
    {
        _assetService = assetService;
        Text = "ScottishGlen - Assets";
        Size = new Size(1200, 750);
        MinimumSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        bool isITAdmin = accessPolicy.IsITAdmin;
        Label assetsTitle = new Label();
        assetsTitle.Text = isITAdmin ?"All Assets" : "My Assets";
        assetsTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        assetsTitle.ForeColor = Color.FromArgb(25, 40, 65);
        assetsTitle.Location = new Point(40, 35);
        assetsTitle.AutoSize = true;
        Controls.Add(assetsTitle);

        var allAssets = _assetService.GetAllAssets()
            .OrderBy(a => a.assetID)
            .ToList();
        var allEmployees = isITAdmin ? _assetService.GetEmployeesForAssignment():new List<ScottishGlenApp.Models.Employee>();
        DataGridView assetsTable = new DataGridView();
        assetsTable.Location = new Point(40, 110);
        assetsTable.Size = new Size(ClientSize.Width - 80, ClientSize.Height - 150);
        assetsTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        assetsTable.ScrollBars = ScrollBars.Both;
        assetsTable.BackgroundColor = Color.White;
        assetsTable.BorderStyle = BorderStyle.FixedSingle;
        assetsTable.ReadOnly = true;
        assetsTable.AllowUserToAddRows = false;
        assetsTable.RowHeadersVisible = false;
        assetsTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        assetsTable.EnableHeadersVisualStyles = false;
        assetsTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 40, 65);
        assetsTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        assetsTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        assetsTable.ColumnHeadersHeight = 40;
        assetsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        assetsTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        assetsTable.RowTemplate.Height = 35;
        assetsTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 245);
        assetsTable.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 40, 65);
        assetsTable.DataSource = allAssets.Select(a=>new{
            AssetID = a.assetID,
            SystemName = a.systemName,
            Type = a.type,
            Manufacturer = a.manufacturer,
            Model = a.model,
            IPAddress = a.ipAddress,
            PurchaseDate = a.purchaseDate?.ToString("dd/MM/yyyy") ?? "Not specified",
            Notes = a.notes,
            AssignedEmployee = isITAdmin ? (allEmployees
                .Where(e=>e.employeeID == a.employeeID)
                .Select(e=>e.firstName + " "+e.lastName)
                .FirstOrDefault() ?? "Unassigned"):"Assigned to you"
        }).ToList();
        Controls.Add(assetsTable);
       
    }
}
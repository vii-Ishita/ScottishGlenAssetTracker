using System;
using System.Drawing;
using System.Windows.Forms;
using ScottishGlenApp.Services;
namespace ScottishGlenApp;

public class SoftwareForm : Form{
    private readonly ISoftwareService _softwareService;
    public SoftwareForm(ISoftwareService softwareService)
    {
        _softwareService = softwareService;
        Text = "ScottishGlen - Software";
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(800,500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Label softwareTitle = new Label();
        softwareTitle.Text = "Software Management";
        softwareTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        softwareTitle.ForeColor = Color.FromArgb(25, 40, 65);
        softwareTitle.Location = new Point(40, 35);
        softwareTitle.AutoSize = true;
        Controls.Add(softwareTitle);

        var allSoftware = _softwareService.GetAllSoftware();
        DataGridView softwareTable = new DataGridView();
        softwareTable.Location = new Point(40, 110);
        softwareTable.Size = new Size(1020, 500);
        softwareTable.BackgroundColor = Color.White;
        softwareTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        softwareTable.BorderStyle = BorderStyle.FixedSingle;
        softwareTable.ReadOnly = true;
        softwareTable.AllowUserToAddRows = false;
        softwareTable.AllowUserToDeleteRows = false;
        softwareTable.RowHeadersVisible = false;
        softwareTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        softwareTable.AllowUserToAddRows = false;
        softwareTable.AllowUserToDeleteRows = false;
        softwareTable.RowHeadersVisible = false;
        softwareTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        softwareTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        softwareTable.MultiSelect = false;
        softwareTable.EnableHeadersVisualStyles = false;
        softwareTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 40, 65);
        softwareTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        softwareTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        softwareTable.ColumnHeadersHeight = 40;
        softwareTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        softwareTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        softwareTable.RowTemplate.Height = 35;
        softwareTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 245);
        softwareTable.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 40, 65);
        softwareTable.DataSource = allSoftware.Select(s=>new{
            SoftwareID = s.softwareID,
            SoftwareName = s.softwareName,
            Version = s.version,
            Manufacturer = s.manufacturer
        }).ToList();
        Controls.Add(softwareTable);
    }
}
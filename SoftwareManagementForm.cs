using System;
using ScottishGlenApp.Services;
using System.Drawing;
using System.Windows.Forms;
namespace ScottishGlenApp;

public class SoftwareManagementForm : Form{
    private readonly ISoftwareService _softwareService;
    private readonly IAssetService _assetService;
    private readonly IAssetSoftwareService _assetSoftwareService;
    private readonly IAccessPolicy _accessPolicy;
    private readonly IAppLogger _logger;
    public SoftwareManagementForm(ISoftwareService softwareService, IAssetService assetService, IAssetSoftwareService assetSoftwareService, IAccessPolicy accessPolicy, IAppLogger logger){
        _softwareService = softwareService;
        _assetService = assetService;
        _assetSoftwareService = assetSoftwareService;
        _accessPolicy = accessPolicy;
        _logger = logger;
        bool isITAdmin = _accessPolicy.IsITAdmin;
        Text = isITAdmin ?"ScottishGlen - Software Management":"ScottishGlen - My Software";
        Size = isITAdmin ?new Size(1200, 850) : new Size(1200, 400);
        AutoScroll = true;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Label title = new Label();
        title.Text = isITAdmin ? "Software Management":"My Software";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(50, 40);
        title.AutoSize = true;
        Controls.Add(title);
        if(!isITAdmin){
            CreateNavigationCard("View My Software",
            "Browse software linked to your hardware",
            50, 130,
            (sender, e) =>{
                using var form = new SoftwareForm(_softwareService);
            form.ShowDialog();
            });
            CreateNavigationCard("View My Links", "View your software installation relationships", 
            600, 130, (sender, e) =>{
                using var form = new ViewLinksForm(_assetService, _softwareService, _assetSoftwareService);
                form.ShowDialog();
            });
            return;
        }
        CreateNavigationCard(
            "+ Add Software",
            "Register new software using detected OS details",
            50, 130,
            (sender, e) =>{
                using var form = new AddSoftwareForm(
                    _softwareService, new SoftwareInfoProvider(),_logger);
                form.ShowDialog();
            });
        CreateNavigationCard(
            "View All Software",
            "Browse all registered software",
            600, 130,
            (sender, e) =>{
                using var form = new SoftwareForm (_softwareService); 
                form.ShowDialog();
            });
        CreateNavigationCard(
            "Edit Software",
            "Update existing software information",
            50, 350,
            (sender, e) =>{
                using var form = new EditSoftwareForm(_softwareService, _logger);
                form.ShowDialog();
            });
        CreateNavigationCard(
            "Delete Software",
            "Remove an existing software record",
            600, 350,
            (sender, e) =>{
                using var form = new DeleteSoftwareForm(_softwareService, _logger);
                form.ShowDialog();
            });
        CreateNavigationCard(
            "Link Software",
            "Associate software with an existing hardware asset",
            50, 570,
            (sender, e) =>{
                using var form = new LinkSoftwareForm( _assetService, _softwareService,_assetSoftwareService, _logger);
                form.ShowDialog();
            });
         CreateNavigationCard(
            "View Links",
            "View hardware and software installation relationships",
            600, 570,
            (sender, e) =>{
                using var form = new ViewLinksForm( _assetService, _softwareService,_assetSoftwareService);
                form.ShowDialog();
            });
    }
        
        private void CreateNavigationCard(
            string title,
            string description,
            int x,
            int y,
            EventHandler clickHandler)
        {
        Panel card = new Panel();
        card.Location = new Point(x, y);
        card.Size = new Size(500, 180);
        card.BackColor = Color.White;
        card.BorderStyle = BorderStyle.FixedSingle;
        card.Cursor = Cursors.Hand;
        Label cardTitle = new Label();
        cardTitle.Text = title;
        cardTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        cardTitle.ForeColor = Color.FromArgb(25, 40, 65);
        cardTitle.Location = new Point(25, 35);
        cardTitle.AutoSize = true;
        card.Controls.Add(cardTitle);
        Label cardDescription = new Label();
        cardDescription.Text = description;
        cardDescription.Font = new Font("Segoe UI", 11);
        cardDescription.ForeColor = Color.Gray;
        cardDescription.Location = new Point(25, 85);
        cardDescription.AutoSize = true;
        card.Controls.Add(cardDescription);
        card.Click += clickHandler;
        cardTitle.Click += clickHandler;
        cardDescription.Click += clickHandler;
        Controls.Add(card);
    }
       
    
}


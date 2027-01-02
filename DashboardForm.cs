using ScottishGlenApp.Data;
using ScottishGlenApp.Services;
namespace ScottishGlenApp;
public partial class DashboardForm: Form{
    private readonly ScottishGlenDbContext _dbContext;
    private readonly IAssetService _assetService;
    private readonly SessionContext _sessionContext;
    private readonly ISoftwareService _softwareService;
    private readonly IAssetSoftwareService _assetSoftwareService;
    private readonly IAccessPolicy _accessPolicy;
    private readonly IAppLogger _logger;
    public DashboardForm(ScottishGlenDbContext dbContext, IAssetService assetService, ISoftwareService softwareService, IAssetSoftwareService assetSoftwareService, SessionContext sessionContext, IAccessPolicy accessPolicy, IAppLogger logger){
        _logger = logger;
        _dbContext = dbContext;
        _assetService = assetService;
        _softwareService = softwareService;
        _assetSoftwareService = assetSoftwareService;
        _sessionContext = sessionContext;
        _accessPolicy = accessPolicy;
        if(!_sessionContext.IsAuthenticated){
            throw new InvalidOperationException(
                "An authenticated session is required."
            );
        }

      bool isITAdmin = _accessPolicy.IsITAdmin;
      int totalAssets = _assetService.GetTotalAssetCount();
      int secondaryCount = isITAdmin
        ? _dbContext.Employees.Count() : _softwareService.GetAllSoftware().Count;
      int totalDepartments = isITAdmin
        ? _dbContext.Departments.Count() : 0;
      int assignedAssets = isITAdmin 
        ? _assetService.GetAssignedAssetCount() : 0;
    var recentAssets = _assetService.GetRecentAssets();
        Text = "ScottishGlen - Dashboard";
        Size = new Size(1500,850);
        BackColor = Color.FromArgb(245, 247, 250);
        StartPosition= FormStartPosition.CenterScreen;
        Panel sidebarPanel = new Panel();
        sidebarPanel.BackColor = Color.FromArgb(25, 40, 65);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Width = 220;
        Controls.Add(sidebarPanel);
        Label brandLabel = new Label();
        brandLabel.Text = "ScottishGlen";
        brandLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        brandLabel.ForeColor = Color.White;
        brandLabel.Location = new Point(20,25);
        brandLabel.AutoSize = true;
        sidebarPanel.Controls.Add(brandLabel);
        Button dashboardButton = new Button();
        dashboardButton.Text = "Dashboard";
        dashboardButton.Location = new Point(20, 110);
        dashboardButton.Size = new Size (180, 45);
        dashboardButton.FlatStyle = FlatStyle.Flat;
        dashboardButton.FlatAppearance.BorderSize=0;
        dashboardButton.BackColor = Color.FromArgb(45, 65, 95);
        dashboardButton.ForeColor = Color.White;
        dashboardButton.Font = new Font("Segoe UI", 11);
        sidebarPanel.Controls.Add(dashboardButton);
        Label dashboardTitle = new Label();
        dashboardTitle.Text = isITAdmin ? "Dashboard Overview" : "My Dashboard";
        dashboardTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        dashboardTitle.ForeColor = Color.FromArgb(25,40,65);
        dashboardTitle.Location = new Point(260, 55);
        dashboardTitle.AutoSize = true;
        Controls.Add(dashboardTitle);
        Label dashboardSubtitle = new Label();
        dashboardSubtitle.Text = isITAdmin ? "ScottishGlen Asset Tracking System" : "Your assigned hardware and linked software";
        dashboardSubtitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
        dashboardSubtitle.ForeColor = Color.FromArgb(110, 120, 135);
        dashboardSubtitle.Location = new Point(262, 105);
        dashboardSubtitle.AutoSize = true;
        Controls.Add(dashboardSubtitle);
        Button addNewAssetButton = new Button();
        addNewAssetButton.Text = "+ Add New Asset";
        addNewAssetButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        addNewAssetButton.ForeColor = Color.White;
        addNewAssetButton.BackColor = Color.FromArgb(25, 40, 65);
        addNewAssetButton.FlatStyle = FlatStyle.Flat;
        addNewAssetButton.FlatAppearance.BorderSize = 0;
        addNewAssetButton.Size = new Size(180,45);
        addNewAssetButton.Location = new Point(1100, 75);
        addNewAssetButton.Cursor = Cursors.Hand;
        Controls.Add(addNewAssetButton);
        Button AssetButton = new Button();
        AssetButton.Text = isITAdmin ? "Assets" : "MyAssets";
        AssetButton.Location = new Point(20, 165);
        AssetButton.Size = new Size (180, 45);
        AssetButton.FlatStyle = FlatStyle.Flat;
        AssetButton.FlatAppearance.BorderSize=0;
        AssetButton.BackColor = Color.FromArgb(25, 40, 65);
        AssetButton.ForeColor = Color.White;
        AssetButton.Font = new Font("Segoe UI", 11);
        sidebarPanel.Controls.Add(AssetButton);
        Button softwareButton = new Button();
        softwareButton.Text = isITAdmin ?"Software" : "My Software";
        softwareButton.Location = new Point(20, 220);
        softwareButton.Size = new Size (180, 45);
        softwareButton.FlatStyle = FlatStyle.Flat;
        softwareButton.FlatAppearance.BorderSize=0;
        softwareButton.BackColor = Color.FromArgb(25, 40, 65);
        softwareButton.ForeColor = Color.White;
        softwareButton.Font = new Font("Segoe UI", 11);
        softwareButton.Cursor = Cursors.Hand;
        softwareButton.Click +=(sender,e) =>{
            using var form = new SoftwareManagementForm(_softwareService, _assetService, _assetSoftwareService, _accessPolicy, _logger);
            form.ShowDialog();
        };
        sidebarPanel.Controls.Add(softwareButton);
        Button EmployeeButton = new Button();
        EmployeeButton.Text = "Employees";
        EmployeeButton.Location = new Point(20, 275);
        EmployeeButton.Size = new Size (180, 45);
        EmployeeButton.FlatStyle = FlatStyle.Flat;
        EmployeeButton.FlatAppearance.BorderSize=0;
        EmployeeButton.BackColor = Color.FromArgb(25, 40, 65);
        EmployeeButton.ForeColor = Color.White;
        EmployeeButton.Font = new Font("Segoe UI", 11);
        EmployeeButton.Click += (sender, e) =>{
            _accessPolicy.RequireITAdmin();
              using var form = new EmployeeManagementForm(_dbContext, _accessPolicy, _logger);
              form.ShowDialog();
        };
        sidebarPanel.Controls.Add(EmployeeButton);
        Button DepartmentButton = new Button();
        DepartmentButton.Text = "Departments";
        DepartmentButton.Location = new Point(20, 330);
        DepartmentButton.Size = new Size (180, 45);
        DepartmentButton.FlatStyle = FlatStyle.Flat;
        DepartmentButton.FlatAppearance.BorderSize=0;
        DepartmentButton.BackColor = Color.FromArgb(25, 40, 65);
        DepartmentButton.ForeColor = Color.White;
        DepartmentButton.Font = new Font("Segoe UI", 11);
        DepartmentButton.Click += (sender, e) =>
        {
            _accessPolicy.RequireITAdmin();
            using var form = new DepartmentsForm(_dbContext, _accessPolicy);
            form.ShowDialog();
        };
        sidebarPanel.Controls.Add(DepartmentButton);
        Panel sessionPanel = new Panel();
        sessionPanel.Height = 180;
        sessionPanel.Dock = DockStyle.Bottom;
        sessionPanel.BackColor = Color.FromArgb(25, 40, 65);
        sidebarPanel.Controls.Add(sessionPanel);
        Panel sessionSeparator = new Panel();
        sessionSeparator.BackColor = Color.FromArgb(65, 85, 110);
        sessionSeparator.Location = new Point(20, 5);
        sessionSeparator.Size = new Size(180, 1);
        sessionPanel.Controls.Add(sessionSeparator);
        Label signedInLabel = new Label();
        signedInLabel.Text = "SIGNED IN AS";
        signedInLabel.Font = new Font("Segoe UI", 9);
        signedInLabel.ForeColor = Color.FromArgb(180, 195, 215);
        signedInLabel.Location = new Point(20, 25);
        signedInLabel.AutoSize = true;
        sessionPanel.Controls.Add(signedInLabel);
        Label currentUserLabel = new Label();
        currentUserLabel.Text = _sessionContext.CurrentUser!.FullName;
        currentUserLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        currentUserLabel.ForeColor = Color.White;
        currentUserLabel.Location = new Point(20, 50);
        currentUserLabel.Size = new Size(180, 45);
        currentUserLabel.AutoEllipsis = true;
        sessionPanel.Controls.Add(currentUserLabel);
        Button logoutButton = new Button();
        logoutButton.Text = "Log out";
        logoutButton.Font = new Font("Segoe UI", 11);
        logoutButton.Location = new Point(20, 105);
        logoutButton.Size = new Size(180, 45);
        logoutButton.BackColor = Color.FromArgb(45, 65, 95);
        logoutButton.ForeColor = Color.White;
        logoutButton.FlatStyle = FlatStyle.Flat;
        logoutButton.FlatAppearance.BorderSize = 0;
        logoutButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 85, 115);
        logoutButton.Cursor = Cursors.Hand;
        logoutButton.Click +=LogoutButton_Click;
        sessionPanel.Controls.Add(logoutButton);
        Panel totalAssetsCard = new Panel();
        totalAssetsCard.Location = new Point(260, 180);
        totalAssetsCard.Size = new Size(290, 130);
        totalAssetsCard.BackColor = Color.White;
        totalAssetsCard.BorderStyle = BorderStyle.None;
        Controls.Add(totalAssetsCard);
        Panel cardBorder = new Panel();
        cardBorder.Location = new Point(259, 179);
        cardBorder.Size = new Size(292, 132);
        cardBorder.BackColor = Color.FromArgb(225, 230, 235);
        Controls.Add(cardBorder);
        cardBorder.SendToBack();
        Label totalAssetsLabel = new Label();
        totalAssetsLabel.Text = isITAdmin ? "TOTAL ASSETS" : "MY ASSETS";
        totalAssetsLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        totalAssetsLabel.ForeColor = Color.FromArgb(110, 120, 135);
        totalAssetsLabel.Location = new Point(25, 25);
        totalAssetsLabel.AutoSize = true;
        totalAssetsCard.Controls.Add(totalAssetsLabel); 
        Label totalAssetsNumber = new Label();
        totalAssetsNumber.Text = totalAssets.ToString();
        totalAssetsNumber.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        totalAssetsNumber.ForeColor = Color.FromArgb(25, 40, 65);
        totalAssetsNumber.Location = new Point(25, 55);
        totalAssetsNumber.AutoSize = true;
        totalAssetsCard.Controls.Add(totalAssetsNumber);
        Panel totalEmployeesCard = new Panel();
        totalEmployeesCard.Location = new Point(570, 180);
        totalEmployeesCard.Size = new Size(290, 130);
        totalEmployeesCard.BackColor = Color.White;
        totalEmployeesCard.BorderStyle = BorderStyle.None;
        Controls.Add(totalEmployeesCard);
        Panel totalEmployeesCardBorder = new Panel();
        totalEmployeesCardBorder.Location = new Point(569, 179);
        totalEmployeesCardBorder.Size = new Size(292, 132);
        totalEmployeesCardBorder.BackColor = Color.FromArgb(225, 230, 235);
        Controls.Add(totalEmployeesCardBorder);
        totalEmployeesCardBorder.SendToBack();
        Label totalEmployeesLabel = new Label();
        totalEmployeesLabel.Text = isITAdmin ? "TOTAL EMPLOYEES" : "MY SOFTWARE";
        totalEmployeesLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        totalEmployeesLabel.ForeColor = Color.FromArgb(110, 120, 135);
        totalEmployeesLabel.Location = new Point(25, 25);
        totalEmployeesLabel.AutoSize = true;
        totalEmployeesCard.Controls.Add(totalEmployeesLabel); 
        Label totalEmployeesNumber = new Label();
        totalEmployeesNumber.Text = secondaryCount.ToString();
        totalEmployeesNumber.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        totalEmployeesNumber.ForeColor = Color.FromArgb(25, 40, 65);
        totalEmployeesNumber.Location = new Point(25, 55);
        totalEmployeesNumber.AutoSize = true;
        totalEmployeesCard.Controls.Add(totalEmployeesNumber);
        Panel totalDepartmentsCard = new Panel();
        totalDepartmentsCard.Location = new Point(880, 180);
        totalDepartmentsCard.Size = new Size(290, 130);
        totalDepartmentsCard.BackColor = Color.White;
        totalDepartmentsCard.BorderStyle = BorderStyle.None;
        Controls.Add(totalDepartmentsCard);
        Panel totalDepartmentsCardBorder = new Panel();
        totalDepartmentsCardBorder.Location = new Point(879, 179);
        totalDepartmentsCardBorder.Size = new Size(292, 132);
        totalDepartmentsCardBorder.BackColor = Color.FromArgb(225, 230, 235);
        Controls.Add(totalDepartmentsCardBorder);
        totalDepartmentsCardBorder.SendToBack();
        Label totalDepartmentsLabel = new Label();
        totalDepartmentsLabel.Text = "TOTAL DEPARTMENTS";
        totalDepartmentsLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        totalDepartmentsLabel.ForeColor = Color.FromArgb(110, 120, 135);
        totalDepartmentsLabel.Location = new Point(25, 25);
        totalDepartmentsLabel.AutoSize = true;
        totalDepartmentsCard.Controls.Add(totalDepartmentsLabel); 
        Label totalDepartmentsNumber = new Label();
        totalDepartmentsNumber.Text = totalDepartments.ToString();
        totalDepartmentsNumber.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        totalDepartmentsNumber.ForeColor = Color.FromArgb(25, 40, 65);
        totalDepartmentsNumber.Location = new Point(25, 55);
        totalDepartmentsNumber.AutoSize = true;
        totalDepartmentsCard.Controls.Add(totalDepartmentsNumber);
        Panel assignedAssetsCard = new Panel();
        assignedAssetsCard.Location = new Point(1190, 180);
        assignedAssetsCard.Size = new Size(290, 130);
        assignedAssetsCard.BackColor = Color.White;
        assignedAssetsCard.BorderStyle = BorderStyle.None;
        Controls.Add(assignedAssetsCard);
        Panel assignedAssetsCardBorder = new Panel();
        assignedAssetsCardBorder.Location = new Point(1189, 179);
        assignedAssetsCardBorder.Size = new Size(292, 132);
        assignedAssetsCardBorder.BackColor = Color.FromArgb(225, 230, 235);
        Controls.Add(assignedAssetsCardBorder);
        assignedAssetsCardBorder.SendToBack();
        Label assignedAssetsLabel = new Label();
        assignedAssetsLabel.Text = "ASSIGNED ASSETS";
        assignedAssetsLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        assignedAssetsLabel.ForeColor = Color.FromArgb(110, 120, 135);
        assignedAssetsLabel.Location = new Point(25, 25);
        assignedAssetsLabel.AutoSize = true;
        assignedAssetsCard.Controls.Add(assignedAssetsLabel); 
        Label assignedAssetsNumber = new Label();
        assignedAssetsNumber.Text = assignedAssets.ToString();
        assignedAssetsNumber.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        assignedAssetsNumber.ForeColor = Color.FromArgb(25, 40, 65);
        assignedAssetsNumber.Location = new Point(25, 55);
        assignedAssetsNumber.AutoSize = true;
        assignedAssetsCard.Controls.Add(assignedAssetsNumber);
        Label recentAssetsTitle = new Label();
        recentAssetsTitle.Text = isITAdmin ? "Recently Added Assets":"My Recent Assets";
        recentAssetsTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        recentAssetsTitle.ForeColor = Color.FromArgb(25, 40, 65);
        recentAssetsTitle.Location = new Point(260, 365);
        recentAssetsTitle.AutoSize = true;
        Controls.Add(recentAssetsTitle);
        Label recentAssetsSubtitle = new Label();
        recentAssetsSubtitle.Text = isITAdmin ? "The five most recently registered assets" : "Up to five recently registered assets assigned to you";
        recentAssetsSubtitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        recentAssetsSubtitle.ForeColor = Color.FromArgb(110, 120, 135);
        recentAssetsSubtitle.Location = new Point(262, 400);
        recentAssetsSubtitle.AutoSize = true;
        Controls.Add(recentAssetsSubtitle);
        DataGridView recentAssetsTable = new DataGridView();
        recentAssetsTable.Location = new Point(260, 440);
        recentAssetsTable.Size = new Size(1200, 210);
        recentAssetsTable.BackgroundColor = Color.White;
        recentAssetsTable.BorderStyle = BorderStyle.FixedSingle;
        recentAssetsTable.ReadOnly = true;
        recentAssetsTable.AllowUserToAddRows = false;
        recentAssetsTable.RowHeadersVisible = false;
        recentAssetsTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        recentAssetsTable.EnableHeadersVisualStyles = false;
        recentAssetsTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 40, 65);
        recentAssetsTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        recentAssetsTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        recentAssetsTable.ColumnHeadersHeight = 35;
        recentAssetsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        recentAssetsTable.DefaultCellStyle.Font = new Font("Segoe UI", 10);;
        recentAssetsTable.RowTemplate.Height = 32;
        recentAssetsTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 245);
        recentAssetsTable.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25,40, 65);
        recentAssetsTable.DefaultCellStyle.ForeColor = Color.FromArgb(25, 40, 65);
        recentAssetsTable.DefaultCellStyle.BackColor = Color.White;
        recentAssetsTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        recentAssetsTable.DataSource = recentAssets
            .Select(a => new{
                AssetID = a.assetID,
                SystemName = a.systemName,
                Type = a.type,
                Manufacturer = a.manufacturer,
                Model = a.model,
                PurchaseDate = a.purchaseDate?.ToString("dd/MM/yyyy")?? "Not specified",
                Notes = a.notes
            })
            .ToList();
        Controls.Add(recentAssetsTable);
        addNewAssetButton.Visible = isITAdmin;
        EmployeeButton.Visible = isITAdmin;
        DepartmentButton.Visible = isITAdmin;
        totalDepartmentsCard.Visible = isITAdmin;
        totalDepartmentsCardBorder.Visible = isITAdmin;
        assignedAssetsCard.Visible = isITAdmin;
        assignedAssetsCardBorder.Visible = isITAdmin;
         AssetButton.Click += (sender, e)=>
        {
            if(_accessPolicy.IsITAdmin){
                using var form = new AssetManagementForm(_assetService, _accessPolicy, _logger);
                form.ShowDialog();
            }else{using var form = new AssetsForm(_assetService, _accessPolicy);
                form.ShowDialog();}
        };
        addNewAssetButton.Click += (sender, e) =>
        {
            _accessPolicy.RequireITAdmin();
            using var addAssetForm = new AddAssetForm(_assetService, new HardwareInfoProvider(), _logger);
            addAssetForm.ShowDialog();
            totalAssetsNumber.Text = _assetService
                .GetTotalAssetCount().ToString();
            assignedAssetsNumber.Text = _assetService
                .GetAssignedAssetCount().ToString();
            recentAssetsTable.DataSource = _assetService.GetRecentAssets()
                .Select(a=>new
                {
                    AssetID = a.assetID,
                    SystemName = a.systemName,
                    Type = a.type,
                    Manufacturer = a.manufacturer,
                    Model = a.model,
                    PurchaseDate = a.purchaseDate?.ToString("dd/MM/yyyy")?? "Not specified",
                    Notes = a.notes
                })
                .ToList();
        };


    }
     private void LogoutButton_Click(object? sender, EventArgs e){
            DialogResult result = MessageBox.Show(this, "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
            if(result == DialogResult.Yes){
                _sessionContext.EndSession();
                Close();
            }
    }
}
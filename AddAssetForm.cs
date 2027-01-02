using ScottishGlenApp.Services;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Models;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp;

public partial class AddAssetForm : Form
{
    private readonly IAssetService _assetService;
    private readonly IHardwareInfoProvider _hardwareInfoProvider;
    private readonly IAppLogger _logger;
    public AddAssetForm(IAssetService assetService, IHardwareInfoProvider hardwareInfoProvider, IAppLogger logger)
    {
        InitializeComponent();
        _assetService = assetService;
        _hardwareInfoProvider = hardwareInfoProvider;
        _logger = logger;
        Text = "ScottishGlen - Add Asset";
        Size = new Size(750, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Add New Asset";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label systemNameLabel=new Label();
        systemNameLabel.Text="System Name: ";
        systemNameLabel.Location= new Point (30,30);
        Controls.Add(systemNameLabel);
        TextBox systemNameTextBox = new TextBox();
        systemNameTextBox.Location= new Point (150,30);
        systemNameTextBox.Width=250;
        systemNameTextBox.ReadOnly=true;
        Controls.Add(systemNameTextBox);
        systemNameTextBox.Text=_hardwareInfoProvider.GetSystemName();
        Label modelLabel=new Label();
        modelLabel.Text="Model: ";
        modelLabel.Location= new Point (30,70);
        Controls.Add(modelLabel);
        TextBox modelTextBox = new TextBox();
        modelTextBox.Location= new Point (150,70);
        modelTextBox.Width=250;
        modelTextBox.ReadOnly=true;
        Controls.Add(modelTextBox);
        Label manufacturerLabel=new Label();
        manufacturerLabel.Text="Manufacturer: ";
        manufacturerLabel.Location= new Point (30,110);
        Controls.Add(manufacturerLabel);
        TextBox manufacturerTextBox = new TextBox();
        manufacturerTextBox.Location= new Point (150,110);
        manufacturerTextBox.Width=250;
        manufacturerTextBox.ReadOnly=true;
        Controls.Add(manufacturerTextBox);
        Label typeLabel=new Label();
        typeLabel.Text="Type: ";
        typeLabel.Location= new Point (30,150);
        Controls.Add(typeLabel);
        TextBox typeTextBox = new TextBox();
        typeTextBox.Location= new Point (150,150);
        typeTextBox.Width=250;
        typeTextBox.ReadOnly=true;
        Controls.Add(typeTextBox);
        Label ipAddressLabel=new Label();
        ipAddressLabel.Text="IP Address: ";
        ipAddressLabel.Location= new Point (30,190);
        Controls.Add(ipAddressLabel);
        TextBox ipAddressTextBox = new TextBox();
        ipAddressTextBox.Location= new Point (150,190);
        ipAddressTextBox.Width=250;
        ipAddressTextBox.ReadOnly=true;
        Controls.Add(ipAddressTextBox);
        Label purchaseDateLabel=new Label();
        purchaseDateLabel.Text="Purchase Date: ";
        purchaseDateLabel.Location= new Point (30,230);
        Controls.Add(purchaseDateLabel);
        DateTimePicker purchaseDatePicker = new DateTimePicker();
        purchaseDatePicker.Location=new Point (150,230);
        purchaseDatePicker.Width=250;
        purchaseDatePicker.Format=DateTimePickerFormat.Short;
        purchaseDatePicker.ShowCheckBox=true;
        purchaseDatePicker.Checked = false;
        Controls.Add(purchaseDatePicker);
        Label notesLabel=new Label();
        notesLabel.Text="Notes: ";
        notesLabel.Location= new Point (30,270);
        Controls.Add(notesLabel);
        TextBox notesTextBox=new TextBox();
        notesTextBox.Location= new Point (150,270);
        notesTextBox.Width=250;
        notesTextBox.Height=70;
        notesTextBox.Multiline=true;
        Controls.Add(notesTextBox);
        Label employeeLabel=new Label();
        employeeLabel.Text="Assigned Employee: ";
        employeeLabel.Location= new Point (30,360);
        Controls.Add(employeeLabel);
        ComboBox employeeComboBox=new ComboBox();
        employeeComboBox.Location = new Point (150,360);
        employeeComboBox.Width=250;
        employeeComboBox.DropDownStyle=ComboBoxStyle.DropDownList;
        Controls.Add(employeeComboBox);
        Button saveAssetButton = new Button();
        saveAssetButton.Text = "Save Asset";
        saveAssetButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        saveAssetButton.ForeColor = Color.White;
        saveAssetButton.BackColor = Color.FromArgb(25, 40, 65);
        saveAssetButton.FlatStyle = FlatStyle.Flat;
        saveAssetButton.FlatAppearance.BorderSize = 0;
        saveAssetButton.Size = new Size(180, 45);
        saveAssetButton.Cursor = Cursors.Hand;
        saveAssetButton.Location = new Point (220, 420);
        Controls.Add(saveAssetButton);
        //Apply consistent styling and positiing to the form controls
        foreach (Control control in Controls){
            if(control != title){
                control.Top += 75;
            }
            if (control is Label label && control !=title){
                label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(25, 40, 65);
                label.AutoSize = true;
            }
            if (control is TextBox || control is ComboBox || control is DateTimePicker){
                control.Left = 220;
            }
        }
        ErrorProvider errorProvider = new ErrorProvider();
        errorProvider.ContainerControl=this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed += (sender, e) => errorProvider.Dispose();
        //Validate the employee selection and handle saving a new asset
        saveAssetButton.Click += (sender, e)=>
        {
            errorProvider.Clear();
            int selectedEmployeeID = employeeComboBox.SelectedValue
                is int selectedID ? selectedID : 0;
            Asset newAsset = new Asset();
            newAsset.systemName = systemNameTextBox.Text;
            newAsset.model=modelTextBox.Text;
            newAsset.manufacturer = manufacturerTextBox.Text;
            newAsset.type = typeTextBox.Text;
            newAsset.ipAddress = ipAddressTextBox.Text;
            if(purchaseDatePicker.Checked==true){
                newAsset.purchaseDate =  purchaseDatePicker.Value.Date;
            } else{
                newAsset.purchaseDate=null;
            }
            newAsset.notes = notesTextBox.Text;
            newAsset.employeeID = selectedEmployeeID;
            var errors = AssetValidator.Validate(
                newAsset.systemName,
                newAsset.model,
                newAsset.manufacturer,
                newAsset.type,
                newAsset.ipAddress,
                newAsset.purchaseDate,
                newAsset.employeeID
            );
            if(errors.TryGetValue("SystemName", out var systemNameError))
                errorProvider.SetError(systemNameTextBox, systemNameError);
            if(errors.TryGetValue("Model", out var modelError))
                errorProvider.SetError(modelTextBox, modelError);
            if(errors.TryGetValue("Manufacturer", out var manufacturerError))
                errorProvider.SetError(manufacturerTextBox, manufacturerError);
            if(errors.TryGetValue("Type", out var typeError))
                errorProvider.SetError(typeTextBox, typeError);
            if(errors.TryGetValue("IPAddress", out var ipError))
                errorProvider.SetError(ipAddressTextBox, ipError);
            if(errors.TryGetValue("PurchaseDate", out var dateError))
                errorProvider.SetError(purchaseDatePicker, dateError);
            if(errors.TryGetValue("Employee", out var employeeError))
                errorProvider.SetError(employeeComboBox, employeeError);
            if(errors.Count > 0){
                return;
            }
            //Save the asset to the database and display the result
            try{
                _assetService.AddAsset(newAsset);
                MessageBox.Show($"Asset saved successfully! Asset ID: {newAsset.assetID}");
                this.Close();
            } catch (DbUpdateException ex){
                _logger.LogError("AddAsset", ex);
                MessageBox.Show(
                    "Unable to save the asset. Please check your details and try again.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
             catch(ArgumentException){
                MessageBox.Show("Please check the asset details and selected employee.",
                "Validation Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }

        };
        //Load employees from the database into the assignment dropdown
        var employees = _assetService.GetEmployeesForAssignment();
        employeeComboBox.DataSource = employees;
        employeeComboBox.DisplayMember = "FullName";
        employeeComboBox.ValueMember = "employeeID";
        employeeComboBox.SelectedIndex = -1;
        //Automatically retireve the computer's model, manufacturer and system type
       modelTextBox.Text = _hardwareInfoProvider.GetModel();
       manufacturerTextBox.Text = _hardwareInfoProvider.GetManufacturer();
       typeTextBox.Text = _hardwareInfoProvider.GetSystemType();
       ipAddressTextBox.Text = _hardwareInfoProvider.GetIPAddress();
       systemNameTextBox.ReadOnly = !string.IsNullOrWhiteSpace(systemNameTextBox.Text);
       modelTextBox.ReadOnly = !string.IsNullOrWhiteSpace(modelTextBox.Text) && modelTextBox.Text != "Unknown";
       manufacturerTextBox.ReadOnly = !string.IsNullOrWhiteSpace(manufacturerTextBox.Text) && manufacturerTextBox.Text != "Unknown";
       typeTextBox.ReadOnly = !string.IsNullOrWhiteSpace(typeTextBox.Text) && typeTextBox.Text !="Unknown";
       ipAddressTextBox.ReadOnly =!string.IsNullOrWhiteSpace(ipAddressTextBox.Text);
    }
}

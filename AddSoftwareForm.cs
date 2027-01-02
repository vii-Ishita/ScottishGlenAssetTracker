using ScottishGlenApp.Services;
using ScottishGlenApp.Validation;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Models;
namespace ScottishGlenApp;

public class AddSoftwareForm : Form
{
    private readonly ISoftwareService _softwareService;
    private readonly ISoftwareInfoProvider _softwareInfoProvider;
    private readonly IAppLogger _logger;
    public AddSoftwareForm(ISoftwareService softwareService, ISoftwareInfoProvider softwareInfoProvider, IAppLogger logger)
    {
        _softwareService = softwareService;
        _softwareInfoProvider = softwareInfoProvider;
        _logger = logger;
        Text = "ScottishGlen - Add Software";
        Size = new Size(750, 450);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Label title = new Label();
        title.Text = "Add New Software";
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 40, 65);
        title.Location = new Point(30, 20);
        title.AutoSize = true;
        Controls.Add(title);
        Label softwareNameLabel=new Label();
        softwareNameLabel.Text="Software Name: ";
        softwareNameLabel.Location= new Point (30,105);
        Controls.Add(softwareNameLabel);
        TextBox softwareNameTextBox = new TextBox();
        softwareNameTextBox.Location= new Point (220,105);
        softwareNameTextBox.Width=350;
        softwareNameTextBox.MaxLength = 150;
        Controls.Add(softwareNameTextBox);
        Label versionLabel=new Label();
        versionLabel.Text="Version: ";
        versionLabel.Location= new Point (30,155);
        Controls.Add(versionLabel);
        TextBox versionTextBox = new TextBox();
        versionTextBox.Location= new Point (220,155);
        versionTextBox.Width=350;
        versionTextBox.MaxLength = 100;
        Controls.Add(versionTextBox);
        Label manufacturerLabel=new Label();
        manufacturerLabel.Text="Manufacturer: ";
        manufacturerLabel.Location= new Point (30,205);
        Controls.Add(manufacturerLabel);
        TextBox manufacturerTextBox = new TextBox();
        manufacturerTextBox.Location= new Point (220,205);
        manufacturerTextBox.Width=350;
        manufacturerTextBox.MaxLength = 100;
        Controls.Add(manufacturerTextBox);
        foreach (Control control in Controls){
            if (control is Label label && control !=title){
                label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(25, 40, 65);
                label.AutoSize = true;
            }
        }
         softwareNameTextBox.Text = _softwareInfoProvider.GetOSName();
            versionTextBox.Text = _softwareInfoProvider.GetOSVersion();
            manufacturerTextBox.Text = _softwareInfoProvider.GetOSManufacturer();
        Button saveSoftwareButton = new Button();
        saveSoftwareButton.Text = "Save Software";
        saveSoftwareButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        saveSoftwareButton.ForeColor = Color.White;
        saveSoftwareButton.BackColor = Color.FromArgb(25, 40, 65);
        saveSoftwareButton.FlatStyle = FlatStyle.Flat;
        saveSoftwareButton.FlatAppearance.BorderSize = 0;
        saveSoftwareButton.Size = new Size(180, 45);
        saveSoftwareButton.Cursor = Cursors.Hand;
        saveSoftwareButton.Location = new Point (220, 275);
        Controls.Add(saveSoftwareButton);
        ErrorProvider errorProvider = new ErrorProvider();
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed +=(sender, e) => errorProvider.Dispose();
        //Validate softwared details and save the new software record
        saveSoftwareButton.Click += (sender, e)=>
        {
            string softwareName = softwareNameTextBox.Text.Trim();
            string version = versionTextBox.Text.Trim();
            string manufacturer = manufacturerTextBox.Text.Trim();
           errorProvider.Clear();
           var errors = SoftwareValidator.Validate(softwareName, version, manufacturer);
           foreach(var error in errors){
            Control? control = error.Key switch{
                "SoftwareName" => softwareNameTextBox,
                "Version" => versionTextBox,
                "Manufacturer" => manufacturerTextBox,
                _ => null
            };
            if(control !=null){
                errorProvider.SetError(control, error.Value);
            }
           }
           if(errors.Count>0){
            return;
           }
         Software newSoftware = new Software();
         newSoftware.softwareName = softwareName;
         newSoftware.version = version;
         newSoftware.manufacturer = manufacturer;
         try{
            _softwareService.AddSoftware(newSoftware);
            MessageBox.Show(
                $"Software saved successfully! Software ID: {newSoftware.softwareID}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            this.Close();
         }
         catch (DbUpdateException ex){
            _logger.LogError("AddSoftware", ex);
            MessageBox.Show(
                "Unable to save the software. Please check your details and try again",
                "Save Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
         }
         catch(ArgumentException){
            MessageBox.Show("Please enter valid software details", "Validation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
         }catch(UnauthorizedAccessException){
            MessageBox.Show("You do not have permission to perform this action", "Access Denied",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
         }
        };
    }  
}

using ScottishGlenApp.Services;
using ScottishGlenApp.Validation;
namespace ScottishGlenApp;
public class LoginForm: Form{
    private readonly IAuthService _authService;
    private readonly SessionContext _sessionContext;
    private readonly TextBox emailTextBox = new TextBox();
    private readonly TextBox passwordTextBox = new TextBox();
    private readonly Button loginButton = new Button();
    private readonly Label errorLabel = new Label();
    private readonly IAppLogger _logger;
    private readonly ErrorProvider errorProvider = new ErrorProvider();
    private bool isLoggingIn = false;
    public LoginForm(IAuthService authService, SessionContext sessionContext, IAppLogger logger){
        _authService = authService;
        _sessionContext = sessionContext;
        _logger = logger;
        InitialiseLoginForm();
    }
    private void InitialiseLoginForm(){
        Text = "ScottishGlen - Login";
        ClientSize = new Size (900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor =Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        Panel brandingPanel = new Panel();
        brandingPanel.BackColor = Color.FromArgb(25,40,65);
        brandingPanel.Dock = DockStyle.Left;
        brandingPanel.Width = 350;
        Controls.Add(brandingPanel);
        Label brandLabel = new Label();
        brandLabel.Text = "ScottishGlen";
        brandLabel.Font = new Font("Segoe UI", 28, FontStyle.Bold);
        brandLabel.ForeColor = Color.White;
        brandLabel.Location = new Point(30,150);
        brandLabel.AutoSize = true;
        brandingPanel.Controls.Add(brandLabel);
        Label systemLabel = new Label();
        systemLabel.Text = "Asset Tracking System";
        systemLabel.Font = new Font("Segoe UI", 14);
        systemLabel.ForeColor = Color.FromArgb(205, 215, 230);
        systemLabel.Location = new Point(35, 215);
        systemLabel.AutoSize = true;
        brandingPanel.Controls.Add(systemLabel);
        Panel separator = new Panel();
        separator.BackColor = Color.FromArgb(140, 165, 200);
        separator.Location = new Point(40, 270);
        separator.Size = new Size(70, 3);
        brandingPanel.Controls.Add(separator);
        Label descriptionLabel = new Label();
        descriptionLabel.Text = "Manage hardware and software assets in one place";
        descriptionLabel.Font = new Font("Segoe UI", 11);
        descriptionLabel.ForeColor = Color.FromArgb(195, 210, 230);
        descriptionLabel.Location = new Point(35, 300);
        descriptionLabel.Size = new Size(285, 85);
        brandingPanel.Controls.Add(descriptionLabel);
        Label securityLabel = new Label();
        securityLabel.Text = "Authorised access only";
        securityLabel.Font = new Font("Segoe UI", 9);
        securityLabel.ForeColor = Color.FromArgb(180, 195, 215);
        securityLabel.Location = new Point(35, 510);
        securityLabel.AutoSize = true;
        brandingPanel.Controls.Add(securityLabel);
        Panel loginPanel = new Panel();
        loginPanel.BackColor = Color.White;
        loginPanel.Location = new Point(395, 40);
        loginPanel.Size = new Size(460, 480);
        loginPanel.BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(loginPanel);
        Label welcomeLabel = new Label();
        welcomeLabel.Text = "Welcome back";
        welcomeLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        welcomeLabel.ForeColor = Color.FromArgb(25, 40, 65);
        welcomeLabel.Location = new Point(35, 25);
        welcomeLabel.AutoSize = true;
        loginPanel.Controls.Add(welcomeLabel);
        Label instructionLabel = new Label();
        instructionLabel.Text = "Sign in to your employee account.";
        instructionLabel.Font = new Font("Segoe UI", 11);
        instructionLabel.ForeColor = Color.FromArgb(110, 120, 135);
        instructionLabel.Location = new Point(40, 80);
        instructionLabel.AutoSize = true;
        loginPanel.Controls.Add(instructionLabel);
        Label emailLabel = new Label();
        emailLabel.Text = "Email address";
        emailLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(25, 40, 65);
        emailLabel.Location = new Point(40, 135);
        emailLabel.AutoSize = true;
        loginPanel.Controls.Add(emailLabel);
        emailTextBox.Location = new Point(45, 165);
        emailTextBox.Width = 365;
        emailTextBox.Font = new Font("Segoe UI", 12);
        emailTextBox.PlaceholderText="Enter your email address";
        emailTextBox.MaxLength = 255;
        emailTextBox.TabIndex = 0;
        emailTextBox.AccessibleName = "Email address";
        loginPanel.Controls.Add(emailTextBox);
        Label passwordLabel = new Label();
        passwordLabel.Text = "Password";
        passwordLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(25, 40, 65);
        passwordLabel.Location = new Point(40, 220);
        passwordLabel.AutoSize = true;
        loginPanel.Controls.Add(passwordLabel);
        passwordTextBox.Location = new Point(45, 250);
        passwordTextBox.Width = 365;
        passwordTextBox.Font = new Font("Segoe UI", 12);
        passwordTextBox.PlaceholderText = "Enter your password";
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.MaxLength = 128;
        passwordTextBox.TabIndex = 1;
        passwordTextBox.AccessibleName = "Password";
        loginPanel.Controls.Add(passwordTextBox);
        CheckBox showPasswordCheckBox = new CheckBox();
        showPasswordCheckBox.Text = "Show password";
        showPasswordCheckBox.Font = new Font("Segoe UI", 10);
        showPasswordCheckBox.ForeColor = Color.FromArgb(80, 90, 105);
        showPasswordCheckBox.Location = new Point(45, 295);
        showPasswordCheckBox.AutoSize = true;
        showPasswordCheckBox.TabIndex = 2;
        showPasswordCheckBox.CheckedChanged +=(sender, e) =>
        {
            passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;

        };
        loginPanel.Controls.Add(showPasswordCheckBox);
        errorLabel.Text = string.Empty;
        errorLabel.Font = new Font("Segoe UI", 10);
        errorLabel.ForeColor = Color.FromArgb(180, 40, 40);
        errorLabel.Location = new Point(40, 330);
        errorLabel.Size = new Size(375, 45);
        errorLabel.Visible = false;
        loginPanel.Controls.Add(errorLabel);
        loginButton.Text = "Sign in";
        loginButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        loginButton.ForeColor = Color.White;
        loginButton.BackColor = Color.FromArgb(25, 40, 65);
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.FlatAppearance.BorderSize = 0;
        loginButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 65, 95);
        loginButton.Location = new Point(45, 390);
        loginButton.Size = new Size(365, 50);
        loginButton.Cursor = Cursors.Hand;
        loginButton.TabIndex = 3;
        loginPanel.Controls.Add(loginButton);
        Disposed +=(sender, e) => errorProvider.Dispose();
        emailTextBox.TextChanged += (sender, e) =>{
            errorProvider.SetError(emailTextBox, "");
            errorLabel.Visible = false;
        };
        passwordTextBox.TextChanged +=(sender, e)=>{
            errorProvider.SetError(passwordTextBox, "");
            if(!isLoggingIn){
                errorLabel.Visible = false;
            }
        };
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        Disposed += (sender, e) => errorProvider.Dispose();
        emailTextBox.TextChanged += (sender, e) =>
        {
            errorProvider.SetError(emailTextBox, "");
            errorLabel.Visible = false;
        };
        passwordTextBox.TextChanged += (sender, e) =>{
            errorProvider.SetError(passwordTextBox, " ");
            if(!isLoggingIn){
                errorLabel.Visible = false;
            }
        };
        AcceptButton = loginButton;
        loginButton.Click += LoginButton_Click;
    }
    private async void LoginButton_Click(object? sender, EventArgs e){
        if(isLoggingIn){
            return;
        }
        string email = emailTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        errorLabel.Visible = false;
        errorProvider.Clear();
        var errors = LoginValidator.Validate(email, password);
        foreach(var error in errors){
            Control? control = error.Key switch{
                "Email" => emailTextBox,
                "Password" => passwordTextBox,
                _=> null
            };
            if(control !=null){
                errorProvider.SetError(control, error.Value);
            }
        }
        if(errors.Count > 0){
            if(errors.ContainsKey("Email")){
                emailTextBox.Focus();
            }else{
                passwordTextBox.Focus();
            }
            return;
        }
        try{
            isLoggingIn = true;
            loginButton.Enabled = false;
            emailTextBox.Enabled = false;
            passwordTextBox.Enabled = false;
            loginButton.Text = "Signing in...";
            var user = await Task.Run(()=> _authService.Authenticate(email, password));
            if(user == null){
                errorLabel.Text = "Invalid email or password.";
                errorLabel.Visible = true;
                return;
            }
            _sessionContext.StartSession(user);
            DialogResult = DialogResult.OK;

        }
        catch(Exception ex){
            _logger.LogError("Authentication", ex);
            errorLabel.Text = "Unable to sign in. Please try again.";
            errorLabel.Visible = true;
        }
        finally{
            passwordTextBox.Clear();
            loginButton.Enabled = true;
            emailTextBox.Enabled = true;
            passwordTextBox.Enabled = true;
            loginButton.Text = "Sign in";
            isLoggingIn = false;
            passwordTextBox.Focus();
        }
    }
        protected override void OnFormClosing(FormClosingEventArgs e){
            if (isLoggingIn && e.CloseReason == CloseReason.UserClosing){
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }

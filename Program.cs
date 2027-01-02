using ScottishGlenApp.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Data;
namespace ScottishGlenApp;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        IAppLogger logger = new FileAppLogger();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (sender, e) =>{
            logger.LogError("UnhandledUIException", e.Exception);
            MessageBox.Show("An unexpected error occured. The application will close. Please restart it.",
            "Application Error", 
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            Application.Exit();
        };
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>{
            if(e.ExceptionObject is Exception ex){
                logger.LogError("UnhandledApplicationException", ex);
            }
        };
        try{
            var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory);
        configuration.AddJsonFile("appsettings.Development.json", optional:false);
        var settings = configuration.Build();
        var connectionString = settings.GetConnectionString("ScottishGlenDatabase");
        var optionsBuilder = new DbContextOptionsBuilder<ScottishGlenDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
        IPasswordHasher passwordHasher = new PasswordHasher();
        SessionContext sessionContext = new SessionContext();
        while (true){
            using (var loginContext = new ScottishGlenDbContext(optionsBuilder.Options)){
                IAuthService authService = new AuthService(loginContext, passwordHasher, logger);
                using var loginForm = new LoginForm(authService, sessionContext, logger);
                if(loginForm.ShowDialog()!=DialogResult.OK || !sessionContext.IsAuthenticated){
                    break;
                }
            }
            using var dbContext = new ScottishGlenDbContext(optionsBuilder.Options);
            IAccessPolicy accessPolicy = new AccessPolicy(sessionContext);
            IAssetService assetService = new AssetService(dbContext, accessPolicy);
            ISoftwareService softwareService = new SoftwareService(dbContext, accessPolicy);
            IAssetSoftwareService assetSoftwareService = new AssetSoftwareService(dbContext, accessPolicy);
            using var dashboardForm = new DashboardForm(dbContext, assetService, softwareService, assetSoftwareService, sessionContext, accessPolicy, logger);
            dashboardForm.ShowDialog();
            if(sessionContext.IsAuthenticated){
                sessionContext.EndSession();
                break;
            }
        }
        }catch (Exception ex){
            logger.LogError("ApplicationStartUpOrExecution", ex);
            MessageBox.Show("The application could not start or continue. Please restart it or contact IT support.",
            "Application Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        }
        
    }
}
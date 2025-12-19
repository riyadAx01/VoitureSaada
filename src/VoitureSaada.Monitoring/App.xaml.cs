using System.Configuration;
using System.Data;
using System.Windows;

namespace VoitureSaada.Monitoring;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        LoginWindow login = new LoginWindow();
        login.Show();
    }
}


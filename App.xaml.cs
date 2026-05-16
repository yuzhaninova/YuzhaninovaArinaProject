using System.Windows;
using WarehouseCore.Services;

namespace arina_project
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var application = new WarehouseApplicationService();
            var organizationsWindow = new OrganizationsWindow(application);
            MainWindow = organizationsWindow;
            organizationsWindow.Show();
        }
    }
}

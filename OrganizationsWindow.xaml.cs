using System.Windows;
using arina_project.UI.Services;
using arina_project.UI.ViewModels;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project
{
    public partial class OrganizationsWindow : Window
    {
        private readonly WarehouseApplicationService application;
        private readonly OrganizationsViewModel viewModel;

        public Organization SelectedOrganization
        {
            get { return viewModel.SelectedOrganization; }
        }

        public OrganizationsWindow(WarehouseApplicationService application)
        {
            InitializeComponent();
            this.application = application;
            viewModel = new OrganizationsViewModel(
                application,
                new WarehouseDialogService(this),
                new WindowMessageService());
            DataContext = viewModel;
        }

        private void OkClick(object sender, RoutedEventArgs e)
        {
            if (SelectedOrganization == null)
            {
                return;
            }

            var mainWindow = new MainWindow(application, SelectedOrganization);
            mainWindow.Show();
        }

        private void CloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

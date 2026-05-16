using System.Windows;
using arina_project.UI.Services;
using arina_project.UI.ViewModels;
using WarehouseCore.Services;

namespace arina_project
{
    public partial class MainWindow : Window
    {
        public MainWindow()
            : this(new WarehouseApplicationService(), null)
        {
        }

        public MainWindow(WarehouseApplicationService application, WarehouseCore.Models.Organization organization)
        {
            InitializeComponent();

            DataContext = new MainViewModel(
                application,
                new WarehouseDialogService(this),
                new WindowMessageService(),
                organization,
                Close);
        }
    }
}

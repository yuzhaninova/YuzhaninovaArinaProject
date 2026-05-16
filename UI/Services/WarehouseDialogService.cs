using System.Windows;
using arina_project.UI;
using Microsoft.Win32;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project.UI.Services
{
    public class WarehouseDialogService : IWarehouseDialogService
    {
        private readonly Window owner;

        public WarehouseDialogService(Window owner)
        {
            this.owner = owner;
        }

        public string RequestText(string title, string prompt, string value)
        {
            var dialog = new NameDialogWindow(title, prompt, value) { Owner = owner };
            return dialog.ShowDialog() == true ? dialog.Value : null;
        }

        public string RequestCsvFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = UiText.CsvFilter,
                Title = UiText.ImportProducts
            };

            return dialog.ShowDialog(owner) == true ? dialog.FileName : null;
        }

        public ProductDraft RequestProduct(DirectoryService directoryService, int warehouseId, Product product)
        {
            var dialog = new ProductEditorWindow(directoryService, warehouseId, product) { Owner = owner };
            return dialog.ShowDialog() == true ? dialog.Draft : null;
        }
    }
}

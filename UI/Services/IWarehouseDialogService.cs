using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project.UI.Services
{
    public interface IWarehouseDialogService
    {
        string RequestText(string title, string prompt, string value);

        string RequestCsvFile();

        ProductDraft RequestProduct(DirectoryService directoryService, int warehouseId, Product product);
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using arina_project.UI;
using arina_project.UI.Commands;
using arina_project.UI.Services;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly WarehouseApplicationService application;
        private readonly IWarehouseDialogService dialogs;
        private readonly IMessageService messages;
        private readonly Action closeAction;
        private Organization selectedOrganization;
        private Warehouse selectedWarehouse;
        private ProductDetails selectedProduct;
        private string organizationContextText;
        private string warehouseContextText;
        private string searchText;

        public ObservableCollection<Organization> Organizations { get; private set; }

        public ObservableCollection<Warehouse> Warehouses { get; private set; }

        public ObservableCollection<ProductDetails> Products { get; private set; }

        public RelayCommand AddOrganizationCommand { get; private set; }

        public RelayCommand EditOrganizationCommand { get; private set; }

        public RelayCommand DeleteOrganizationCommand { get; private set; }

        public RelayCommand AddWarehouseCommand { get; private set; }

        public RelayCommand EditWarehouseCommand { get; private set; }

        public RelayCommand DeleteWarehouseCommand { get; private set; }

        public RelayCommand AddProductCommand { get; private set; }

        public RelayCommand EditProductCommand { get; private set; }

        public RelayCommand DeleteProductCommand { get; private set; }

        public RelayCommand ReceiveProductCommand { get; private set; }

        public RelayCommand WriteOffProductCommand { get; private set; }

        public RelayCommand ImportProductsCommand { get; private set; }

        public RelayCommand OpenInvoiceListCommand { get; private set; }

        public RelayCommand CreateIncomingInvoiceCommand { get; private set; }

        public RelayCommand CreateOutgoingInvoiceCommand { get; private set; }

        public RelayCommand EditInvoiceCommand { get; private set; }

        public RelayCommand DeleteInvoiceCommand { get; private set; }

        public RelayCommand CloseCommand { get; private set; }

        public string WindowTitle
        {
            get { return SelectedOrganization == null ? UiText.AppTitle : SelectedOrganization.Name; }
        }

        public Organization SelectedOrganization
        {
            get { return selectedOrganization; }
            set
            {
                if (selectedOrganization == value)
                {
                    return;
                }

                selectedOrganization = value;
                OnPropertyChanged();
                OnPropertyChanged("WindowTitle");
                LoadWarehouses();
                RefreshCommands();
            }
        }

        public Warehouse SelectedWarehouse
        {
            get { return selectedWarehouse; }
            set
            {
                if (selectedWarehouse == value)
                {
                    return;
                }

                selectedWarehouse = value;
                OnPropertyChanged();
                LoadProducts();
                RefreshCommands();
            }
        }

        public ProductDetails SelectedProduct
        {
            get { return selectedProduct; }
            set
            {
                if (selectedProduct == value)
                {
                    return;
                }

                selectedProduct = value;
                OnPropertyChanged();
                RefreshCommands();
            }
        }

        public string OrganizationContextText
        {
            get { return organizationContextText; }
            private set
            {
                organizationContextText = value;
                OnPropertyChanged();
            }
        }

        public string WarehouseContextText
        {
            get { return warehouseContextText; }
            private set
            {
                warehouseContextText = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get { return searchText; }
            set
            {
                if (searchText == value)
                {
                    return;
                }

                searchText = value;
                OnPropertyChanged();
                LoadProducts();
            }
        }

        public MainViewModel(WarehouseApplicationService application, IWarehouseDialogService dialogs, IMessageService messages)
            : this(application, dialogs, messages, null, null)
        {
        }

        public MainViewModel(WarehouseApplicationService application, IWarehouseDialogService dialogs, IMessageService messages, Organization initialOrganization)
            : this(application, dialogs, messages, initialOrganization, null)
        {
        }

        public MainViewModel(WarehouseApplicationService application, IWarehouseDialogService dialogs, IMessageService messages, Organization initialOrganization, Action closeAction)
        {
            this.application = application;
            this.dialogs = dialogs;
            this.messages = messages;
            this.closeAction = closeAction;
            Organizations = new ObservableCollection<Organization>();
            Warehouses = new ObservableCollection<Warehouse>();
            Products = new ObservableCollection<ProductDetails>();
            OrganizationContextText = UiText.SelectOrganization;
            WarehouseContextText = UiText.SelectOrganizationAndWarehouse;
            CreateCommands();
            selectedOrganization = initialOrganization;
            LoadOrganizations();
        }

        private void CreateCommands()
        {
            AddOrganizationCommand = new RelayCommand(AddOrganization);
            EditOrganizationCommand = new RelayCommand(EditOrganization, HasOrganization);
            DeleteOrganizationCommand = new RelayCommand(DeleteOrganization, HasOrganization);
            AddWarehouseCommand = new RelayCommand(AddWarehouse, HasOrganization);
            EditWarehouseCommand = new RelayCommand(EditWarehouse, HasWarehouse);
            DeleteWarehouseCommand = new RelayCommand(DeleteWarehouse, HasWarehouse);
            AddProductCommand = new RelayCommand(AddProduct, HasWarehouse);
            EditProductCommand = new RelayCommand(EditProduct, HasProduct);
            DeleteProductCommand = new RelayCommand(DeleteProduct, HasProduct);
            ReceiveProductCommand = new RelayCommand(delegate { ChangeProductQuantity(true); }, HasProduct);
            WriteOffProductCommand = new RelayCommand(delegate { ChangeProductQuantity(false); }, HasProduct);
            ImportProductsCommand = new RelayCommand(ImportProducts, HasWarehouse);
            OpenInvoiceListCommand = new RelayCommand(ShowInvoiceList);
            CreateIncomingInvoiceCommand = new RelayCommand(delegate { ChangeProductQuantity(true); }, HasProduct);
            CreateOutgoingInvoiceCommand = new RelayCommand(delegate { ChangeProductQuantity(false); }, HasProduct);
            EditInvoiceCommand = new RelayCommand(ShowEditInvoiceInfo);
            DeleteInvoiceCommand = new RelayCommand(ShowDeleteInvoiceInfo);
            CloseCommand = new RelayCommand(CloseWindow);
        }

        private void LoadOrganizations()
        {
            Fill(Organizations, application.GetOrganizations());
            if (Organizations.Count > 0 && selectedOrganization == null)
            {
                SelectedOrganization = Organizations[0];
            }
            else
            {
                OnPropertyChanged("SelectedOrganization");
                OnPropertyChanged("WindowTitle");
                LoadWarehouses();
            }
        }

        private void LoadWarehouses()
        {
            OrganizationContextText = SelectedOrganization == null ? UiText.SelectOrganization : UiText.OrganizationPrefix + SelectedOrganization.Name;
            Fill(Warehouses, application.GetWarehouses(SelectedOrganization));
            SelectedWarehouse = Warehouses.Count > 0 ? Warehouses[0] : null;
            if (SelectedWarehouse == null)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            if (SelectedOrganization == null || SelectedWarehouse == null)
            {
                WarehouseContextText = UiText.SelectOrganizationAndWarehouse;
                Products.Clear();
                SelectedProduct = null;
                return;
            }

            WarehouseContextText = SelectedOrganization.Name + UiText.ContextSeparator + SelectedWarehouse.Name;
            Fill(Products, FilterProducts(application.GetProducts(SelectedWarehouse)));
            SelectedProduct = null;
        }

        private void AddOrganization()
        {
            var value = dialogs.RequestText(UiText.NewOrganization, UiText.CompanyName, string.Empty);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Organizations.Add(value);
                SelectedOrganization = null;
                LoadOrganizations();
            });
        }

        private void EditOrganization()
        {
            var value = dialogs.RequestText(UiText.EditOrganization, UiText.CompanyName, SelectedOrganization.Name);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Organizations.Update(SelectedOrganization.Id, value);
                LoadOrganizations();
            });
        }

        private void DeleteOrganization()
        {
            var value = dialogs.RequestText(UiText.DeleteOrganization, UiText.DeleteOrganizationPrompt, string.Empty);
            if (value == null || value != SelectedOrganization.Name)
            {
                messages.ShowInfo(UiText.DeleteNotConfirmed);
                return;
            }

            application.Organizations.Delete(SelectedOrganization.Id);
            SelectedOrganization = null;
            LoadOrganizations();
        }

        private void AddWarehouse()
        {
            var value = dialogs.RequestText(UiText.NewWarehouse, UiText.WarehouseName, string.Empty);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Warehouses.Add(SelectedOrganization.Id, value);
                LoadWarehouses();
            });
        }

        private void EditWarehouse()
        {
            var value = dialogs.RequestText(UiText.EditWarehouse, UiText.WarehouseName, SelectedWarehouse.Name);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Warehouses.Update(SelectedWarehouse.Id, value);
                LoadWarehouses();
            });
        }

        private void DeleteWarehouse()
        {
            if (!messages.Confirm(UiText.DeleteWarehouseConfirm))
            {
                return;
            }

            application.Warehouses.Delete(SelectedWarehouse.Id);
            LoadWarehouses();
        }

        private void AddProduct()
        {
            var draft = dialogs.RequestProduct(application.Directories, SelectedWarehouse.Id, null);
            if (draft == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Products.Add(draft);
                LoadProducts();
            });
        }

        private void EditProduct()
        {
            var product = application.Products.GetById(SelectedProduct.Id);
            var draft = dialogs.RequestProduct(application.Directories, SelectedProduct.WarehouseId, product);
            if (draft == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Products.Update(SelectedProduct.Id, draft);
                LoadProducts();
            });
        }

        private void DeleteProduct()
        {
            if (!messages.Confirm(UiText.DeleteProductConfirm))
            {
                return;
            }

            application.Products.Delete(SelectedProduct.Id);
            LoadProducts();
        }

        private void ChangeProductQuantity(bool receive)
        {
            if (SelectedProduct == null)
            {
                messages.ShowInfo(UiText.SelectProduct);
                return;
            }

            var title = receive ? UiText.ReceiveProduct : UiText.WriteOffProduct;
            var value = dialogs.RequestText(title, UiText.QuantityPrompt, UiText.DefaultQuantity);
            if (value == null)
            {
                return;
            }

            int quantity;
            if (!int.TryParse(value, out quantity))
            {
                messages.ShowInfo(UiText.MovementQuantityMustBeInteger);
                return;
            }

            RunAction(delegate
            {
                StockDocument document;
                if (receive)
                {
                    document = application.StockMovements.CreateIncoming(SelectedProduct.Id, quantity);
                }
                else
                {
                    document = application.StockMovements.CreateOutgoing(SelectedProduct.Id, quantity);
                }

                LoadProducts();
                messages.ShowInfo(UiText.InvoiceCreated + document.Id);
            });
        }

        private void ImportProducts()
        {
            var path = dialogs.RequestCsvFile();
            if (path == null)
            {
                return;
            }

            RunAction(delegate
            {
                var count = application.ProductImporter.Import(path, SelectedWarehouse.Id);
                LoadProducts();
                messages.ShowInfo(UiText.ImportCompleted + count);
            });
        }

        private void ShowInvoiceList()
        {
            if (SelectedWarehouse == null)
            {
                messages.ShowInfo(UiText.SelectWarehouse);
                return;
            }

            var documents = application.GetStockDocuments(SelectedWarehouse);
            if (documents.Count == 0)
            {
                messages.ShowInfo(UiText.NoInvoices);
                return;
            }

            messages.ShowInfo(BuildInvoiceList(documents));
        }

        private void ShowEditInvoiceInfo()
        {
            messages.ShowInfo(UiText.EditInvoiceMessage);
        }

        private void ShowDeleteInvoiceInfo()
        {
            messages.ShowInfo(UiText.DeleteInvoiceMessage);
        }

        private void CloseWindow()
        {
            if (closeAction != null)
            {
                closeAction();
            }
        }

        private IEnumerable<ProductDetails> FilterProducts(IEnumerable<ProductDetails> products)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return products;
            }

            var value = SearchText.Trim().ToLowerInvariant();
            var result = new List<ProductDetails>();
            foreach (var product in products)
            {
                if (Contains(product.Name, value) || Contains(product.Category, value) || Contains(product.Manufacturer, value) || Contains(product.Supplier, value) || Contains(product.Article, value))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        private static bool Contains(string source, string value)
        {
            return source != null && source.ToLowerInvariant().Contains(value);
        }

        private static string BuildInvoiceList(IEnumerable<StockDocument> documents)
        {
            var builder = new StringBuilder();
            builder.AppendLine(UiText.InvoiceListTitle);
            foreach (var document in documents)
            {
                var type = document.Type == StockDocumentType.Incoming ? UiText.IncomingInvoiceShort : UiText.OutgoingInvoiceShort;
                builder.Append("#");
                builder.Append(document.Id);
                builder.Append(" ");
                builder.Append(type);
                builder.Append(" ");
                builder.AppendLine(document.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
                foreach (var item in document.Items)
                {
                    builder.Append("  ");
                    builder.Append(item.Article);
                    builder.Append(" ");
                    builder.Append(item.Name);
                    builder.Append(": ");
                    builder.AppendLine(item.Quantity.ToString());
                }
            }

            return builder.ToString();
        }

        private void RunAction(Action action)
        {
            try
            {
                action();
                RefreshCommands();
            }
            catch (Exception ex)
            {
                messages.ShowError(ex.Message);
            }
        }

        private bool HasOrganization()
        {
            return SelectedOrganization != null;
        }

        private bool HasWarehouse()
        {
            return SelectedWarehouse != null;
        }

        private bool HasProduct()
        {
            return SelectedProduct != null;
        }

        private void RefreshCommands()
        {
            EditOrganizationCommand.RaiseCanExecuteChanged();
            DeleteOrganizationCommand.RaiseCanExecuteChanged();
            AddWarehouseCommand.RaiseCanExecuteChanged();
            EditWarehouseCommand.RaiseCanExecuteChanged();
            DeleteWarehouseCommand.RaiseCanExecuteChanged();
            AddProductCommand.RaiseCanExecuteChanged();
            EditProductCommand.RaiseCanExecuteChanged();
            DeleteProductCommand.RaiseCanExecuteChanged();
            ReceiveProductCommand.RaiseCanExecuteChanged();
            WriteOffProductCommand.RaiseCanExecuteChanged();
            ImportProductsCommand.RaiseCanExecuteChanged();
            CreateIncomingInvoiceCommand.RaiseCanExecuteChanged();
            CreateOutgoingInvoiceCommand.RaiseCanExecuteChanged();
        }

        private static void Fill<T>(ObservableCollection<T> collection, IEnumerable<T> items)
        {
            collection.Clear();
            foreach (var item in items)
            {
                collection.Add(item);
            }
        }
    }
}

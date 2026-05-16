using System;
using System.Globalization;
using System.Windows;
using arina_project.UI;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project
{
    public partial class ProductEditorWindow : Window
    {
        private readonly int warehouseId;

        public ProductDraft Draft { get; private set; }

        public ProductEditorWindow(DirectoryService directoryService, int warehouseId, Product product)
        {
            InitializeComponent();
            this.warehouseId = warehouseId;
            Draft = new ProductDraft();

            CategoryBox.ItemsSource = directoryService.GetCategories();
            ManufacturerBox.ItemsSource = directoryService.GetManufacturers();
            SupplierBox.ItemsSource = directoryService.GetSuppliers();

            if (product == null)
            {
                TitleText.Text = UiText.AddProduct;
                PriceBox.Text = "0";
                QuantityBox.Text = "0";
                DiscountBox.Text = "0";
                SelectFirstValues();
            }
            else
            {
                TitleText.Text = UiText.EditProduct;
                ArticleBox.Text = product.Article;
                NameBox.Text = product.Name;
                CategoryBox.SelectedValue = product.CategoryId;
                ManufacturerBox.SelectedValue = product.ManufacturerId;
                SupplierBox.SelectedValue = product.SupplierId;
                PriceBox.Text = product.Price.ToString(CultureInfo.CurrentCulture);
                QuantityBox.Text = product.Quantity.ToString(CultureInfo.CurrentCulture);
                DiscountBox.Text = product.DiscountPercent.ToString(CultureInfo.CurrentCulture);
                PhotoBox.Text = product.PhotoPath;
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            decimal price;
            int quantity;
            decimal discount;

            if (!decimal.TryParse(PriceBox.Text, out price))
            {
                ShowValidation(UiText.PriceMustBeNumber);
                return;
            }

            if (!int.TryParse(QuantityBox.Text, out quantity))
            {
                ShowValidation(UiText.QuantityMustBeInteger);
                return;
            }

            if (!decimal.TryParse(DiscountBox.Text, out discount))
            {
                ShowValidation(UiText.DiscountMustBeNumber);
                return;
            }

            if (CategoryBox.SelectedValue == null || ManufacturerBox.SelectedValue == null || SupplierBox.SelectedValue == null)
            {
                ShowValidation(UiText.FillProductDirectories);
                return;
            }

            Draft = new ProductDraft
            {
                WarehouseId = warehouseId,
                Article = ArticleBox.Text,
                Name = NameBox.Text,
                CategoryId = Convert.ToInt32(CategoryBox.SelectedValue),
                ManufacturerId = Convert.ToInt32(ManufacturerBox.SelectedValue),
                SupplierId = Convert.ToInt32(SupplierBox.SelectedValue),
                Price = price,
                Quantity = quantity,
                DiscountPercent = discount,
                PhotoPath = PhotoBox.Text
            };

            DialogResult = true;
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void SelectFirstValues()
        {
            if (CategoryBox.Items.Count > 0)
            {
                CategoryBox.SelectedIndex = 0;
            }

            if (ManufacturerBox.Items.Count > 0)
            {
                ManufacturerBox.SelectedIndex = 0;
            }

            if (SupplierBox.Items.Count > 0)
            {
                SupplierBox.SelectedIndex = 0;
            }
        }

        private static void ShowValidation(string message)
        {
            MessageBox.Show(message, UiText.ValidationTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

using DataAccess;
using DataAccess.Models;
using System;
using System.Windows;

namespace WpfApp.Windows
{
    public partial class ProductWindow : Window
    {
        private readonly int? _productId;

        public ProductWindow()
        {
            InitializeComponent();

            _productId = null;
            Title = "Добавление товара";
        }

        public ProductWindow(int productId)
        {
            InitializeComponent();

            _productId = productId;
            Title = "Редактирование товара";

            LoadProductData();
        }

        private void LoadProductData()
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products.Find(_productId);

                if (product == null)
                    return;

                NameBox.Text = product.Name;
                DescriptionBox.Text = product.Description;
                ManufacturerBox.Text = product.Manufacturer;
                SupplierBox.Text = product.Supplier;
                CategoryBox.Text = product.Category;
                StockQuantityBox.Text = product.StockQuantity.ToString();
                PriceBox.Text = product.Price.ToString();
                DiscountBox.Text = (product.Discount * 100).ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите название товара.");
                    return;
                }

                using (var db = new AppDbContext())
                {
                    Product product;

                    if (_productId.HasValue)
                    {
                        product = db.Products.Find(_productId.Value);

                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден.");
                            return;
                        }
                    }
                    else
                    {
                        product = new Product();

                        db.Products.Add(product);
                    }

                    product.Name = NameBox.Text;
                    product.Description = DescriptionBox.Text;
                    product.Manufacturer = ManufacturerBox.Text;
                    product.Supplier = SupplierBox.Text;
                    product.Category = CategoryBox.Text;
                    product.StockQuantity = int.Parse(StockQuantityBox.Text);
                    product.Price = decimal.Parse(PriceBox.Text);
                    product.Discount = float.Parse(DiscountBox.Text) / 100f;
                    product.IsActive = true;

                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
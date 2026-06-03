using DataAccess;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp.Windows;

namespace WpfApp.Pages
{
    public partial class ProductPage : UserControl
    {
        public ProductPage()
        {
            InitializeComponent();

            Loaded += ProductPage_Loaded;
        }

        private void ProductPage_Loaded(object sender, RoutedEventArgs e)
        {
            cmbSort.SelectedIndex = 0;
            RefreshData();
        }

        private void RefreshData()
        {
            using (var db = new AppDbContext())
            {
                var query = db.Products.AsQueryable();

                switch (cmbSort.SelectedIndex)
                {
                    case 1:
                        query = query.OrderBy(p => p.Price);
                        break;

                    case 2:
                        query = query.OrderByDescending(p => p.Price);
                        break;

                    default:
                        query = query.OrderBy(p => p.Id);
                        break;
                }

                ProductsGrid.ItemsSource = query
                    .Select(p => new
                    {
                        ID = p.Id,
                        Название = p.Name,
                        Описание = p.Description,
                        Производитель = p.Manufacturer,
                        Поставщик = p.Supplier,
                        Категория = p.Category,
                        Цена = p.Price,
                        Остаток = p.StockQuantity,
                        Скидка = p.Discount * 100 + "%",
                        Статус = p.IsActive
                            ? "Активен"
                            : "Снят с продажи"
                    })
                    .ToList();
            }
        }

        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                RefreshData();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductWindow();

            if (window.ShowDialog() == true)
            {
                RefreshData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для редактирования.");
                return;
            }

            dynamic selected = ProductsGrid.SelectedItem;

            int id = selected.ID;

            var window = new ProductWindow(id);

            if (window.ShowDialog() == true)
            {
                RefreshData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите товар для удаления!",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            dynamic selected = ProductsGrid.SelectedItem;

            int id = selected.ID;
            string productName = selected.Название;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар '{productName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    bool hasOrders =
                        db.Orders.Any(o => o.ProductId == id);

                    if (hasOrders)
                    {
                        MessageBox.Show(
                            "Невозможно удалить товар, так как он используется в заказах.",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

                        return;
                    }

                    var product = db.Products.Find(id);

                    if (product != null)
                    {
                        db.Products.Remove(product);
                        db.SaveChanges();

                        MessageBox.Show(
                            "Товар успешно удалён.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        RefreshData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
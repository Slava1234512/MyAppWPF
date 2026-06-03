using DataAccess;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp.Pages
{
    public partial class OrderPage : UserControl
    {
        public OrderPage()
        {
            InitializeComponent();

            Loaded += OrderPage_Loaded;
        }

        private void OrderPage_Loaded(object sender, RoutedEventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            RefreshData();
        }

        private void RefreshData()
        {
            using (var db = new AppDbContext())
            {
                var query = db.Orders
                    .Include(o => o.Product)
                    .Include(o => o.Client)
                    .AsQueryable();

                string selectedStatus =
                    (cmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();

                if (!string.IsNullOrEmpty(selectedStatus) &&
                    selectedStatus != "Все статусы")
                {
                    query = query.Where(o => o.Status == selectedStatus);
                }

                OrdersGrid.ItemsSource = query
                    .Select(o => new
                    {
                        ID = o.Id,
                        Товар = o.Product.Name,
                        Клиент = o.Client.FullName,
                        Адрес = o.DeliveryAddress,
                        Статус = o.Status,
                        ДатаСоздания = o.CreatedAt,
                        ДатаВыдачи = o.IssuedAt
                    })
                    .ToList();
            }
        }

        private void cmbStatus_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                RefreshData();
        }
    }
}
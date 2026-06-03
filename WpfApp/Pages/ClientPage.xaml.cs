using DataAccess;
using System.Windows.Controls;

namespace WpfApp.Pages;

public partial class ClientPage : UserControl
{
    public ClientPage()
    {
        InitializeComponent();

        Loaded += (s, e) => RefreshData();
    }

    private void RefreshData(string filter = "")
    {
        using var db = new AppDbContext();

        var query = db.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
            query = query.Where(c => c.FullName.Contains(filter));

        ClientsGrid.ItemsSource = query
            .Select(c => new
            {
                ID = c.Id,
                ФИО = c.FullName,
                Адрес = c.Address,
                Телефон = c.PhoneNumber
            })
            .ToList();
    }

    private void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        RefreshData(SearchInput.Text);
    }

    private void BtnReset_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        SearchInput.Clear();
        RefreshData();
    }
}
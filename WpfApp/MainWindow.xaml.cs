using System.Windows;
using System.Windows.Controls;
using WpfApp.Pages;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadPage(UserControl page)
        {
            MainContent.Content = page;
        }

        private void BtnClient_Click(object sender, RoutedEventArgs e)
        {
            LoadPage(new ClientPage());
        }

        private void BtnProduct_Click(object sender, RoutedEventArgs e)
        {
            LoadPage(new ProductPage());
        }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            LoadPage(new OrderPage());
        }
    }
}
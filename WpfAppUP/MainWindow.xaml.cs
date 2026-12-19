using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfAppUP.Pages;
using WpfAppUP.Models;

namespace WpfAppUP
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (!(e.Content is Page page)) return;
            this.Title = $"Обувь - {page.Title}";
            if (e.Content is Pages.AutorizationPage)
            {
                Reg.Visibility = Visibility.Collapsed;
                fio.Visibility = Visibility.Collapsed;
                Products.Visibility = Visibility.Collapsed;
                Orders.Visibility = Visibility.Collapsed;
                Prod.Visibility = Visibility.Collapsed;
            }
            else if (e.Content is Pages.OrderPage)
            {
                fio.Visibility = Visibility.Visible;
                Reg.Visibility = Visibility.Visible;
                fio.Text = CurrentUser.NowUser.Name;
                if (CurrentUser.NowUser.IDRole == 1)
                {
                    Products.Visibility = Visibility.Visible;
                    Orders.Visibility = Visibility.Collapsed;
                    Prod.Visibility = Visibility.Visible;
                }
                else if (CurrentUser.NowUser.IDRole == 2)
                {
                    Orders.Visibility = Visibility.Visible;
                }
            }
            else
            {
                Reg.Visibility = Visibility.Visible;
                Prod.Visibility = Visibility.Collapsed;
                if (CurrentUser.NowUser != null)
                {
                    fio.Visibility = Visibility.Visible;
                    Reg.Visibility = Visibility.Visible;
                    fio.Text = CurrentUser.NowUser.Name;
                    if (CurrentUser.NowUser.IDRole == 1)
                    {
                        Products.Visibility = Visibility.Visible;
                        Orders.Visibility = Visibility.Visible;
                    }
                    else if (CurrentUser.NowUser.IDRole == 2)
                    {
                        Orders.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (CurrentUser.NowUser != null)
                {
                    CurrentUser.NowUser = null;
                    MainFrame.Navigate(new AutorizationPage());
                }
                else if (CurrentUser.NowUser == null)
                {
                    MainFrame.Navigate(new AutorizationPage());
                }
                CurrentUser.NowUser = null;
            }
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new NewProductPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderPage());
        }

        private void Prod_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductPage());
        }
    }
}

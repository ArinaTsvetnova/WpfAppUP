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
using WpfAppUP.Models;

namespace WpfAppUP.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        List<Order> orders = Core.Context.Order.ToList();
        public OrderPage()
        {
            InitializeComponent();
            Load();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.NowUser.IDRole != 1)
                MessageHelp.ShowError("Нет нужного уровня доступа");
            else
                NavigationService.Navigate(new NewOrderPage());
        }

        private void Ord_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = Ord.SelectedItem as Order;
            NavigationService.Navigate(new ChangeOrderPage(selectedItem));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Order selectedOrder = btn.DataContext as Order;
            if (CurrentUser.NowUser.IDRole != 1)
            {
                MessageHelp.ShowError("Нет нужного уровня доступа");
                return;
            }
            else
            {
                var result = MessageBox.Show("Хотите ли вы удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    OrderProduct here = Core.Context.OrderProduct.FirstOrDefault(g => g.IDOrder == selectedOrder.ID);
                    if (here != null)
                    {
                        Core.Context.OrderProduct.Remove(here);
                        Core.Context.SaveChanges();
                    }
                    else
                    {
                        Core.Context.Order.Remove(selectedOrder);
                        Core.Context.SaveChanges();
                        MessageBox.Show("Заказ успешно удалён!");
                        NavigationService.Navigate(new OrderPage());
                    }
                }
            }
        }
        private void Load()
        {
            Ord.ItemsSource = null;
            Ord.ItemsSource = orders;
        }
    }
}

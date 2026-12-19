using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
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
    /// Логика взаимодействия для NewOrderPage.xaml
    /// </summary>
    public partial class NewOrderPage : Page
    {
        List<User> users = Core.Context.User.ToList();
        List<Point> points = Core.Context.Point.ToList();
        List<Product> products = Core.Context.Product.ToList();
        public NewOrderPage()
        {
            InitializeComponent();
            Product.ItemsSource = products;
            Product.SelectedValuePath = "ID";
            Product.DisplayMemberPath = "Name";
            Product.SelectedIndex = -1;

            Point.ItemsSource = points;
            Point.SelectedValuePath = "ID";
            Point.DisplayMemberPath = "Adress";
            Point.SelectedIndex = 0;

            User.ItemsSource = users;
            User.SelectedValuePath = "ID";
            User.DisplayMemberPath = "Name";
            User.SelectedIndex = 0;

            List<Status> statuses = new List<Status>
            {
                new Status { Stat = "Новый" },
                new Status { Stat = "Завершен" }
            };
            Stats.ItemsSource = statuses;
            Stats.SelectedIndex = 0;
            Stats.DisplayMemberPath = "Stat";
        }
        private void Product_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Product.SelectedItem is Product selectedProduct)
            {
                Art.Text = selectedProduct.Artikl;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Product.SelectedItem == null ||
                string.IsNullOrEmpty(Count.Text) ||
                Stats.SelectedIndex == -1 ||
                DatePicker.SelectedDate == null ||
                DateEnd.SelectedDate == null)
            {
                MessageHelp.ShowError("Не все поля заполнены");
                return;
            }

            if (!int.TryParse(Count.Text, out int count) || count <= 0)
            {
                MessageHelp.ShowError("Некорректное количество");
                return;
            }

            string status = Stats.SelectedIndex == 0 ? "Новый" : "Завершен";

            int pointId = (int)Point.SelectedValue;
            int userId = (int)User.SelectedValue;
            Product selectedProduct = Product.SelectedItem as Product;

            Order newOrder = new Order
            {
                Articul = selectedProduct.Artikl,
                StartDate = (DateTime)DatePicker.SelectedDate,
                EndDate = (DateTime)DateEnd.SelectedDate,
                IDPoint = pointId,
                IDUser = userId,
                Code = 0,
                Status = status
            };

            Core.Context.Order.Add(newOrder);
            Core.Context.SaveChanges();

            ///<summary>
            /// Создание связующей записи в таблице OrderpRroduct для сохранения количества конкретного товара в заказе
            ///</summary>
            OrderProduct orderProduct = new OrderProduct
            {
                IDOrder = newOrder.ID,
                IDProduct = selectedProduct.ID,
                Count = count
            };

            Core.Context.OrderProduct.Add(orderProduct);
            Core.Context.SaveChanges();

            MessageHelp.ShowInfo("Заказ добавлен");
            NavigationService.Navigate(new OrderPage());
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessageHelp.ShowInfo("Заказ не добавлен");
            NavigationService.Navigate(new OrderPage());
        }
    }
}

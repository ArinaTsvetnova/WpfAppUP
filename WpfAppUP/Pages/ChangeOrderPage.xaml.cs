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
    /// Логика взаимодействия для ChangeOrderPage.xaml
    /// </summary>
    public partial class ChangeOrderPage : Page
    {
        public Order order { get; set; }
        List<User> users = Core.Context.User.ToList();
        List<Point> point = Core.Context.Point.ToList();
        public ChangeOrderPage(Order o)
        {
            order = o;
            InitializeComponent();
            Art.Text = order.Articul;
            Stats.Text = order.Status;

            Point.ItemsSource = point;
            Point.SelectedValuePath = "ID";
            Point.DisplayMemberPath = "Adress";
            Point.SelectedValue = order.IDPoint;

            User.ItemsSource = users;
            User.SelectedValuePath = "ID";
            User.DisplayMemberPath = "Name";
            User.SelectedValue = order.IDUser;

            DatePicker.SelectedDate = order.StartDate;
            DateEnd.SelectedDate = order.EndDate;
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessageHelp.ShowInfo("Изменения не сохранены");
            NavigationService.GoBack();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Art.Text != order.Articul)
            {
                order.Articul = Art.Text;
                Core.Context.SaveChanges();
            }
            if (Stats.Text != order.Status)
            {
                order.Status = Stats.Text;
                Core.Context.SaveChanges();
            }
            int NewPoint = (int)Point.SelectedValue;
            if (NewPoint != order.IDPoint)
            {
                order.IDPoint = NewPoint;
                Core.Context.SaveChanges();
            }
            int NewUser = (int)User.SelectedValue;
            if (NewUser != order.IDUser)
            {
                order.IDUser = NewUser;
                Core.Context.SaveChanges();
            }
            if (DatePicker.SelectedDate != order.StartDate)
            {
                if (DatePicker.SelectedDate != null)
                    order.StartDate = (DateTime)DatePicker.SelectedDate;
            }
            if (DateEnd.SelectedDate != order.EndDate)
            {
                if (DateEnd.SelectedDate != null)
                    order.EndDate = (DateTime)DateEnd.SelectedDate;
            }
            MessageHelp.ShowInfo("Информация сохранена");
            NavigationService.Navigate(new OrderPage());
        }
    }
}

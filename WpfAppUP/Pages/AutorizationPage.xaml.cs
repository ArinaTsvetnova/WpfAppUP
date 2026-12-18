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
    /// Логика взаимодействия для AutorizationPage.xaml
    /// </summary>
    public partial class AutorizationPage : Page
    {
        List<User> users = Core.Context.User.ToList();
        public AutorizationPage()
        {
            InitializeComponent();
        }
        private void Acc_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(login.Text) && string.IsNullOrEmpty(password.Text))
            {
                MessageBox.Show("Заполните поля!");
            }
            else
            {
                if (login.Text != null && password.Text != null)
                {
                    User afuser = users.FirstOrDefault(U => U.Login == login.Text);
                    if (afuser == null)
                    {
                        MessageBox.Show("Пользователь с таким логином не найден!");
                    }
                    else
                    {
                        string pas = password.Text;
                        if (afuser.Password == pas)
                        {
                            CurrentUser.NowUser = afuser;
                            MessageBox.Show("Вы вошли в свой аккаунт!");
                            NavigationService.Navigate(new ProductPage());
                        }
                        else
                        {
                            MessageBox.Show("Неверный пароль");
                        }
                    }
                }
            }
        }

        private void ToMain_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductPage());
        }
    }
}

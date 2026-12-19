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
            
        }
    }
}

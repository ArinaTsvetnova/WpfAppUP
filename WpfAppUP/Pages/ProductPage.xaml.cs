using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        List<Product> products = Core.Context.Product.Include(p => p.SizeProduct).ToList();
        public virtual ICollection<SizeProduct> SizeProduct { get; set; }
        public ProductPage()
        {
            InitializeComponent();
            Load();
            if (CurrentUser.NowUser == null || CurrentUser.NowUser.IDRole == 3)
            {
                priveleg.Visibility = Visibility.Collapsed;
            }
            else
            {
                priveleg.Visibility = Visibility.Visible;
            }
            List<Ssort> ssort = new List<Ssort>()
            {
                new Ssort
                { Name = "Все товары" },
                new Ssort
                { Name = "По возрастанию" },
                new Ssort
                { Name = "По убыванию" }
            };
            sort.ItemsSource = ssort;
            sort.DisplayMemberPath = "Name";
            sort.SelectedIndex = 0;
            List<Ffiltr> ffiltr = new List<Ffiltr>()
            {
                new Ffiltr
                { Name = "Все поставщики" },
                new Ffiltr
                { Name = "Kari" },
                new Ffiltr
                { Name = "Обувь для вас" }
            };
            filtr.ItemsSource = ffiltr;
            filtr.DisplayMemberPath = "Name";
            filtr.SelectedIndex = 0;
            List.ItemsSource = products;
        }

        private void ApplyFilters()
        {
            List<Product> query = products;

            if (filtr.SelectedIndex == 1)
            {
                query = query.Where(b => b.IDProvider == 1).ToList();
            }
            else if (filtr.SelectedIndex == 2)
            {
                query = query.Where(b => b.IDProvider == 2).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search.Text))
            {
                string searchText = search.Text.ToLower();
                query = query.Where(d =>
                    d.Name.ToLower().Contains(searchText) ||
                    d.Type.Name.ToLower().Contains(searchText) ||
                    d.Discription.ToLower().Contains(searchText)).ToList();
            }

            if (sort.SelectedIndex == 1)
            {
                query = query.OrderBy(b => b.SizeProduct.Count).ToList();
            }
            else if (sort.SelectedIndex == 2)
            {
                query = query.OrderByDescending(b => b.SizeProduct.Count).ToList();
            }

            List.ItemsSource = query.ToList();
        }

        private void sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void filtr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void search_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }
        public int TotalCount
        {
            get
            {
                if (SizeProduct == null)
                    return 0;

                return SizeProduct.Sum(s => s.Count);
            }
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {

            if (CurrentUser.NowUser == null)
            {
                MessageBox.Show("У вас нет прав доступа!");
            }
            else if (CurrentUser.NowUser.IDRole != 1)
            {
                MessageBox.Show("У вас нет прав доступа!");
            }
            else
            {
                Button btn = sender as Button;
                Product selectProduct = btn.DataContext as Product;
                if (selectProduct == null)
                {
                    MessageBox.Show("Товар недоступен, попробуйте зайти позднее");
                }
                //NavigationService.Navigate(new ChangeProductPage(selectProduct));
            }
        }
        public void Load()
        {
            List.ItemsSource = null;
            List.ItemsSource = products;
        }
    }
}

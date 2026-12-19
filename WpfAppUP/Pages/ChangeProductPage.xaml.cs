using Microsoft.Win32;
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
    /// Логика взаимодействия для ChangeProductPage.xaml
    /// </summary>
    public partial class ChangeProductPage : Page
    {
        public Product product { get; set; }
        private Product selectProduct;
        public int idtype;
        public int idmaker;
        public int idprovider;
        public string filename;
        List<Type> producttipes;
        List <Fabricator> fabricator;
        List<Provider> providers;
        public ChangeProductPage(Product p)
        {
            selectProduct = p;
            product = p;
            InitializeComponent();
            ID.Text = p.ID.ToString();
            Name.Text = p.Name;
            Description.Text = p.Discription;

            producttipes = Core.Context.Type.ToList();
            Type.ItemsSource = producttipes;
            Type.DisplayMemberPath = "Name";
            Type.SelectedIndex = selectProduct.IDType - 1;

            fabricator = Core.Context.Fabricator.ToList();
            Maker.ItemsSource = fabricator;
            Maker.DisplayMemberPath = "Name";
            Maker.SelectedIndex = selectProduct.IDFabricator - 1;

            providers = Core.Context.Provider.ToList();
            Provider.ItemsSource = providers;
            Provider.DisplayMemberPath = "Name";
            Provider.SelectedIndex = selectProduct.IDProvider - 1;

            Price.Text = p.Price.ToString();
            Unit.Text = p.Unit.ToString();

            Sale.Text = p.Sale.ToString();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Name.Text != selectProduct.Name)
            {
                selectProduct.Name = Name.Text;
                Core.Context.SaveChanges();
            }
            if (Unit.Text != selectProduct.Unit)
            {
                selectProduct.Unit = Unit.Text;
                Core.Context.SaveChanges();
            }
            if (int.TryParse(Price.Text, out int result))
            {
                if (Convert.ToInt32(Price.Text) != selectProduct.Price)
                {
                    selectProduct.Price = Convert.ToInt32(Price.Text);
                    Core.Context.SaveChanges();
                }
            }
            else
            {
                MessageBox.Show("Введите число, а не текст!");
            }
            if(Convert.ToInt32(Count1.Text) != selectProduct.SizeProduct.Count)
            if (Convert.ToInt32(Sale.Text) != selectProduct.Sale)
            {
                selectProduct.Sale = Convert.ToInt32(Sale.Text);
                Core.Context.SaveChanges();
            }
            if (Description.Text != selectProduct.Discription)
            {
                selectProduct.Discription = Description.Text;
                Core.Context.SaveChanges();
            }
            if (idtype != selectProduct.IDType)
            {
                selectProduct.IDType = idtype;
                Core.Context.SaveChanges();
            }
            if (idmaker != selectProduct.IDFabricator)
            {
                selectProduct.IDFabricator = idmaker;
                Core.Context.SaveChanges();
            }
            if (idprovider != selectProduct.IDProvider)
            {
                selectProduct.IDProvider = idprovider;
                Core.Context.SaveChanges();
            }
            selectProduct.ImageP = filename;
            MessageBox.Show("Изменения сохранены!");
            NavigationService.Navigate(new ProductPage());
        }

        private void Foto_Click(object sender, RoutedEventArgs e)
        {
            var result = new OpenFileDialog();
            if (result.ShowDialog() == true)
            {
                filename = result.FileName;
            }
            MessageBox.Show("Фото изменено!");
        }

        private void Type_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedType = Type.SelectedItem as Type;
            idtype = selectedType.ID;
        }

        private void Maker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedMaker = Maker.SelectedItem as Fabricator;
            idmaker = selectedMaker.ID;
        }

        private void Provider_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedProvider = Provider.SelectedItem as Provider;
            idprovider = selectedProvider.ID;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Хотите ли вы удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                var here = Core.Context.OrderProduct.FirstOrDefault(g => g.IDProduct == selectProduct.ID);
                if (here != null)
                {
                    MessageBox.Show("Невозможно удалить товар! Он заказан!");
                }
                else
                {
                    Core.Context.Product.Remove(selectProduct);
                    Core.Context.SaveChanges();
                    MessageBox.Show("Товар успешно удалён!");
                    NavigationService.Navigate(new ProductPage());
                }
            }
        }
    }
}

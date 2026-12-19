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
    /// Логика взаимодействия для NewProductPage.xaml
    /// </summary>
    public partial class NewProductPage : Page
    {
        public int idtype;
        public int idmaker;
        public int idprovider;
        public string filename;
        List<Type> producttipes = Core.Context.Type.ToList();
        List<Fabricator> maker = Core.Context.Fabricator.ToList();
        List<Provider> providers = Core.Context.Provider.ToList();
        public NewProductPage()
        {
            InitializeComponent();
            Type.ItemsSource = producttipes;
            Type.DisplayMemberPath = "Name";
            Type.SelectedIndex = 0;

            Maker.ItemsSource = maker;
            Maker.DisplayMemberPath = "Name";
            Maker.SelectedIndex = 0;

            Provider.ItemsSource = providers;
            Provider.DisplayMemberPath = "Name";
            Provider.SelectedIndex = 0;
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
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Product NewPro = new Product
            {
                Artikl = Article.Text,
                Name = Name.Text,
                Unit = Unit.Text,
                Price = Convert.ToInt32(Price.Text),
                Sale = Convert.ToInt32(Sale.Text),
                Discription = Description.Text,
                Image = null,
                IDType = idtype,
                IDFabricator = idmaker,
                IDProvider = idprovider
            };
            Core.Context.Product.Add(NewPro);
            Core.Context.SaveChanges();
            MessageBox.Show("Товар добавлен!");
            NavigationService.Navigate(new ProductPage());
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
    }
}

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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfAppUP.Models;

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
        List<Size> sizes = Core.Context.Size.ToList();
        List<SizeCountItem> sizeItems = new List<SizeCountItem>();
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
            foreach (var size in sizes)
            {
                sizeItems.Add(new SizeCountItem { Size = size, Count = 0 });
            }
            SizeList.ItemsSource = sizeItems;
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
            if (string.IsNullOrEmpty(Article.Text) || string.IsNullOrEmpty(Name.Text) ||
               string.IsNullOrEmpty(Description.Text) || string.IsNullOrEmpty(Unit.Text) ||
               string.IsNullOrEmpty(Price.Text) || string.IsNullOrEmpty(SizeLine.Text))
            {
                MessageHelp.ShowError("Заполните все поля");
                return;
            }
            Product NewPro = new Product
            {
                Artikl = Article.Text,
                Name = Name.Text,
                Unit = Unit.Text,
                Price = float.Parse(Price.Text),
                Discription = Description.Text,
                Sale = int.Parse(Sale.Text),
                SizeLine = SizeLine.Text,
                IDType = idtype,
                IDFabricator = idmaker,
                IDProvider = idprovider
            };
            Core.Context.Product.Add(NewPro);

            try
            {
                Core.Context.SaveChanges();
                if (!string.IsNullOrWhiteSpace(filename))
                {
                    NewPro.ImageP = filename;
                    Core.Context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errors = "";
                foreach (var eve in ex.EntityValidationErrors)
                {
                    errors += $"Сущность: {eve.Entry.Entity.GetType().Name}\n";
                    foreach (var ve in eve.ValidationErrors)
                    {
                        errors += $"  Поле: {ve.PropertyName} — {ve.ErrorMessage}\n";
                    }
                }
                MessageBox.Show("Ошибка валидации:\n" + errors);
                return;
            }

            if (!string.IsNullOrWhiteSpace(filename))
            {
                NewPro.ImageP = filename;
                Core.Context.SaveChanges();
            }

            foreach (var item in sizeItems)
            {
                if (item.Count > 0)
                {
                    Core.Context.SizeProduct.Add(new SizeProduct
                    {
                        IDProduct = NewPro.ID,
                        IDSize = item.Size.ID,
                        Count = item.Count
                    });
                }
            }
            Core.Context.SaveChanges();

            MessageHelp.ShowInfo("Продукт добавлен");
            NavigationService.Navigate(new ProductPage());
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessageHelp.ShowWarning("Продукт не добавлен");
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
        public class SizeCountItem
        {
            public Size Size { get; set; }
            public int Count { get; set; }
        }
    }
}

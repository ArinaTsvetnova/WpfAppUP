using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfAppUP
{
    public partial class Product
    {
        public string ImageP
        {
            get
            {
                string folder = Path.Combine(Environment.CurrentDirectory, "Imades");
                string placeholder = Path.Combine(folder, "picture.png");

                if (string.IsNullOrWhiteSpace(Image))
                    return placeholder;

                string fileName = Path.GetFileName(Image.Replace('\\', '/'));
                if (string.IsNullOrEmpty(fileName))
                    return placeholder;

                string fullPath = Path.Combine(folder, fileName);
                if (File.Exists(fullPath))
                    return fullPath;

                string altPath = Path.Combine(Environment.CurrentDirectory, fileName);
                if (File.Exists(altPath))
                    return altPath;

                return placeholder;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) return;

                try
                {
                    string folder = Path.Combine(Environment.CurrentDirectory, "Imades");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Path.GetFileName(value);
                    if (string.IsNullOrEmpty(fileName)) return;

                    string dest = Path.Combine(folder, fileName);

                    if (!string.Equals(Path.GetFullPath(value),
                                       Path.GetFullPath(dest),
                                       StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(value, dest, true);
                    }

                    Image = fileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения картинки:\n" + ex.Message);
                }
            }
        }
    }
}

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
                string path = $"{Environment.CurrentDirectory}{Image}";
                if (!string.IsNullOrWhiteSpace(Image) && File.Exists(path))
                    return path;
                return $"{Environment.CurrentDirectory}\\Magic\\picture.png";
            }
            set
            {
                try
                {

                    string fileName = System.IO.Path.GetFileName(value);
                    string destinationPath = System.IO.Path.Combine(
                        System.IO.Path.Combine(Environment.CurrentDirectory, "Magic"), fileName);
                    File.Copy(value, destinationPath, true);
                    Image = @"\Magic\" + fileName;
                }
                catch (Exception ex) { MessageBox.Show($"{ex}"); }
            }
        }
    }
}

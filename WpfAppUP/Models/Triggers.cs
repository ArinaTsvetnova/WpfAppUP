using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppUP
{
    public partial class Product
    {
        public bool bigsale { get => Sale > 15; }
        public bool notsale { get => Sale != 0; }
        public bool ccount { get => SizeProduct.Count == 0; }
        public double NewPrice
        {
            get { return Price * (100 - Sale) / 100; }
        }
    }
}

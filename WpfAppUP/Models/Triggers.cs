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
        public bool ccount { get => TotalCount == 0; }
        public double NewPrice
        {
            get { return Price * (100 - Sale) / 100; }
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
    }
}

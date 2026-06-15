using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class Product
    {
        public decimal price;
        public string n;
        public Product(string Name, decimal Price)
        {
            price = Price;
            n = Name;
        }
        public string GetInfo() => $"{n} - {price} руб";
    }
}

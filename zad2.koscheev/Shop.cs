using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class Shop
    {
        private Dictionary<Product, int> products;
        public Shop()
        {
            products = new Dictionary<Product, int>();
        }
        //добавление товара
        public void AddProd(Product product, int count)
        {
            if (products.ContainsKey(product))
                products[product] += count;
            else products.Add(product, count);
        }
        //создание и добавление товара
        public void Create(string name, decimal price, int count)
        {
            Product prod = new Product(name, price);
            AddProd(prod, count);
        }
        //продажа товара по имени
        public string Sell(string name)
        {
            Product prod = FindProduct(name);
            if (prod == null)
                return "товар не найден";
            if (products[prod] == 0)
                return "не в наличии";
            products[prod]--;
            return $"товар \"{name}\" продан";
        }
        //поиск товара по имени
        private Product FindProduct(string name)
        {
            foreach (var p in products.Keys)
            {
                if (p.n == name)
                    return p;
            }
            return null;
        }
        //список всех товаров
        public string FetAllP()
        {
            if (products.Count == 0)
                return "товаров нет";
            StringBuilder s = new StringBuilder();
            s.AppendLine("+++ список товаров +++\n");
            foreach (var p in products)
            {
                s.AppendLine($"{p.Key.GetInfo()} | кол-во: {p.Value}");
            }
            return s.ToString();
        }
    }
}

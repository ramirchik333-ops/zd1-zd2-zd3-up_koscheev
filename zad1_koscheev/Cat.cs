using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad1_koscheev
{
    class Cat
    {
        private string n;
        private double ves;
        public Cat(string CatName, double CatVes)
        {
            Name = CatName;
            Ves = CatVes;
        }
        public void Meow()
        {
            Console.WriteLine($"{n}: Мяу^^");
            Console.ReadLine();
        }
       
        public string Name
        {
            get
            {
                return n;
            }
            set
            {
                bool only = true;
                foreach (var c in value)
                {
                    if (!char.IsLetter(c))
                    {
                        only = false;
                    }
                }
                if (only)
                {
                    n = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя");
                }
            }
        }
        public double Ves
        {
            get
            {
                return ves;
            }
            set
            {
                if (value > 0)
                {
                    ves = value;
                }
                else Console.WriteLine($"{value} - неправильный вес");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad1_koscheev
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("введите количество котов/кошек");
            int m = int.Parse(Console.ReadLine());
            for (int i = 0; i < m; i++)
            {
                Console.WriteLine("ввдите имя шерстяного: ");
                string names = Console.ReadLine();
                Console.WriteLine("введите его вес(кг)");
                double q = double.Parse(Console.ReadLine());
                Cat oo = new Cat(names, q);
                Console.ReadKey();
            }
        }
    }
}

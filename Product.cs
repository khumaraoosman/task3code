using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Product
    {
        public string name;
        public string Description;
        public int count;
        public bool IsStock;
        double _price;

        public double Price
        {

            get
            {
                return _price;
            }
            set
            {
                if (value < 0)
                {
                    _price = 0;
                }
                else
                {
                    _price = value;
                }

            }
        }
        public Product(string name, int count, double price)
        {
            this.name = name;
            this.count = count;
            this.Price = price;
        }
        public void Sale()
        {
            if (count==0)
            {
                Console.WriteLine("mehsul yoxdur");
            }
            else
            {
                Console.WriteLine("mehsul satildi");
            }
        }

    }
}

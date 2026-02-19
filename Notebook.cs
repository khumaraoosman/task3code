using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Notebook : Product
    {
        byte _ram;
        public byte RAM {
            get
            {
                return _ram;
            }
            
            set
            {
                if(value < 0)
                {
                    _ram = 0;
                }
                else
                {
                    _ram = value;
                }

            }
                
        }
        public int storage;
        public Notebook(string name, int count, double price, byte ram, int storage) : base(name,count, price)
        {
            this._ram = ram;
            this.storage = storage;
            
        }
        public string GetFullInfo()
        {
            return $"name:{name}, count:{count}, Price: {Price}, Ram:{_ram}, Storage:{storage}";
        }
        public void ShowFullData()
        {
            string data = GetFullInfo();
            Console.WriteLine($"ders:{data}");
        }
    }
}

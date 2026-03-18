using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class Products
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Products(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
    internal class Phone: Products
    {
        public string Brand { get; set; }
        public int Storage { get; set; }

        public Phone(string name, double  price, string brand, int storage)
            : base(name, price)
        {
            Brand = brand;
            Storage = storage;
        }
    }
}

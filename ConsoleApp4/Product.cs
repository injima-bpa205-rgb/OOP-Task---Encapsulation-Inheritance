using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Product

    {


        public string name { get; set; }
        public int price { get; set; }
        public int stock { get; set; }
        public int Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative.");
                }
                else
                {
                    price = value;
                }
            }
        }
        public int Stock
        {
            get { return stock; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Stock cannot be negative.");
                }
                else
                {
                    stock = value;
                }
            }
        }
    }
}

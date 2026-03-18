using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Laptop:Products
    { 
 public string Processor{ get; set; }
        public int RAM { get; set; }
        public Laptop(string name, double price, string brand, int ram)
            : base(name, price)
        { 
            Processor = Processor;
            RAM = ram;
        }
    }
}

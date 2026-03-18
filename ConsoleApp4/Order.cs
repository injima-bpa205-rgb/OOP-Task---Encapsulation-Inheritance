using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ConsoleApp4
{
    public class Order
    {
        public string Customer { get; set; }
        public string Product { get; set; }
        public int quantity { get; set; }
        public double totalPrice { get; }
        public int Quantity
        {
            get { return quantity; }

            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Quantity cannot be negative.");
                }
                else
                {
                    quantity = value;
                }
            }
        }
        
    }

}






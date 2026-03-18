using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Costumer: User
    {
     private int _balance;
        private int balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Balance cannot be negative.");
                }
                else
                {
                    balance = value;
                }
            }
        }
    }
}

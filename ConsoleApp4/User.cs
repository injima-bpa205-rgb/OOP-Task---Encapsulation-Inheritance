using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class User
    {
        public string name { get; set; }
        public string Email { get; set; }

        public string email
        {
            get
            {
                return email;
            }

            set
            {
                if (string.IsNullOrEmpty(value))
                {
                   Console.WriteLine("Email cannot be empty.");
                }
                email = value;
            }
    }
}
}

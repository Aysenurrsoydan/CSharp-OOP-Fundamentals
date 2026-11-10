using System;
using System.Collections.Generic;
using System.Text;

namespace EncapsulationAndInheritance
{
    internal class Person
    {
        public string FirstName;
        public string LastName;
        private int age;

        public int AGE
        { 
            get 
            {
                return age; 
            }
            set 
            { 
                if (value<0)
                {
                    Console.WriteLine("Age cannot be negative! Default value 18 is assigned. ");
                    age = 18;
                }
                else
                {
                    age = value;
                }
            }
        }
        public void ShowpersonInfo()
        {
            Console.WriteLine($"First Name: {FirstName}");
            Console.WriteLine($"Last Name: {LastName}");
            Console.WriteLine($"Age: {AGE}");
        }
            
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EncapsulationAndInheritance
{
    public class Person
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public Person(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public virtual void GetDetails()
        {
            Console.WriteLine($"[Person] Name: {Name}, Email: {Email}");
        }
    }
}

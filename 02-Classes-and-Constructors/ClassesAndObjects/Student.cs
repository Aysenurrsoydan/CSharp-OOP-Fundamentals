using System;
using System.Collections.Generic;
using System.Text;

namespace ClassesAndObjects
{
    public class Student
    {
        public int Id;
        public string FirstName;

        public string LastName;
        public double Gpa;
        public bool IsActive;

        public void StudentDisplay()
        {
            Console.WriteLine($"Student ID: {Id} {FirstName} {LastName}");
            Console.WriteLine($"GPA: {Gpa}");

            if(IsActive)
            {
                Console.WriteLine("Status: Active");
            }
            else
            {
                Console.WriteLine("Status: Inactive");
            }

        }
    }
}

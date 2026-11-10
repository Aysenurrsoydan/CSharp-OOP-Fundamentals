using System;
using System.Collections.Generic;
using System.Text;

namespace EncapsulationAndInheritance
{
    internal class Student : Person
    {
        public string StudentNumber;
        private double gpa;

        public double GPA
        {
            get
            {
                return gpa;
            }
            set
            {
                if (value >= 0.0 && value <= 4.0)
                {
                    gpa = value;
                }
                else
                {
                    Console.WriteLine("GPA must be between 0.0 and 4.0! Default value 0.0 is assigned.");
                    gpa = 0.0;
                }
            }
        }

        public void ShowStudentInfo()
        {
            ShowpersonInfo();
            Console.WriteLine($"Student Number: {StudentNumber}");
            Console.WriteLine($"GPA: {GPA}");

        }

    }
}

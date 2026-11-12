using System;
using System.Collections.Generic;
using System.Text;

namespace EncapsulationAndInheritance
{
    public class StudentInherited : Person
    {
        public int StudentId { get; set; }

        public StudentInherited(string name, string email, int studentId) : base(name, email)
        {
            StudentId = studentId;
        }
        public override void GetDetails()
        {
            Console.WriteLine($"[Student] Name: {Name}, Email: {Email}, Student ID: {StudentId}");
        }
    }
}

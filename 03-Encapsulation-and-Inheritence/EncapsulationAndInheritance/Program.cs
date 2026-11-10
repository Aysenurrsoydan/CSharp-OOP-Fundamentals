using System.Globalization;

namespace EncapsulationAndInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter First Name: ");
            string inputFirstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string inputLastName = Console.ReadLine();

            Console.Write("Enter Age: ");
            int inputAge = int.Parse(Console.ReadLine());

            Console.Write("Enter Student Number: ");
            string inputStudentNumber = Console.ReadLine();

            Console.Write("Enter GPA: ");
            double inputGpa = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            
            Student student1 = new Student
            {
                FirstName = inputFirstName,
                LastName = inputLastName,
                AGE = inputAge,
                StudentNumber = inputStudentNumber,
                GPA = inputGpa
            };

            Console.WriteLine();
            Console.WriteLine("--- Student Details ---");
            student1.ShowStudentInfo();

        }
    }
}

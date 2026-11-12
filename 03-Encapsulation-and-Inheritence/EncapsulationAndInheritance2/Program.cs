using EncapsulationAndInheritance;

namespace EncapsulationAndInheritance2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new Person("Ahmet", "ahmet@gmail.com");
            person1.GetDetails();

            Console.WriteLine("----------------------------------");

            StudentInherited student1 = new StudentInherited("Aysenur", "aysenur@atu.edu.tr", 101);
            student1.GetDetails(); 
        }
    }
}

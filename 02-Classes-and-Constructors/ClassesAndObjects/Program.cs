namespace ClassesAndObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("STUDENT INFORMATION");

            Student student1 = new Student();
            student1.Id = 1;
            student1.FirstName = "Ayşenur";
            student1.LastName = "Soydan";
            student1.Gpa = 3.16;
            student1.IsActive = true;

            student1.StudentDisplay();

            Console.WriteLine("-----------------------------------");

            Student student2 = new Student
            {
                Id = 2,
                FirstName = "Ahmet",
                LastName = "Yılmaz",
                Gpa = 2.50,
                IsActive = false
            };

            student2.StudentDisplay();
        }
    }
}

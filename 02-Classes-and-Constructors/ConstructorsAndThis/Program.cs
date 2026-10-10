namespace ConstructorsAndThis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            car1.Brand = "Volkswagen";
            car1.Model = "Passat";
            car1.Year = 2017;
            car1.Price = 1670000;
            car1.GetCarInfo();

            Car car2=new Car("BMW","M3",2023,3500000);
            car2.GetCarInfo();
        }
    }
}

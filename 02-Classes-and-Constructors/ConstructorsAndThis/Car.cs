using System;

namespace ConstructorsAndThis
{
    internal class Car
    {
        public string Brand;
        public string Model;
        public int Year;
        public double Price;

        public Car()
        {
            Console.WriteLine("Default constructor executed. A default car was created.");
        }

        public Car(string brand, string model, int year, double price)
        {
            this.Brand = brand;
            this.Model = model;
            this.Year = year;
            this.Price = price;
        }

        public void GetCarInfo()
        {
            Console.WriteLine($"Brand: {this.Brand}, Model: {this.Model}, Year: {this.Year}, Price: {this.Price}");
        }
    }
}

using System;


namespace Constructors_and_static_members
{
    internal class Task1
    {

        static void Main0()
        {
            Car car1 = new Car();  
            Car car2 = new Car("Toyota", "Camry", 180);  
            Car car3 = new Car("BMW", "X5", 220); 

            Console.WriteLine("Информация об автомобилях:");
            car1.PrintInfo();
            car2.PrintInfo();
            car3.PrintInfo();

            Console.WriteLine($"\nОбщее количество созданных автомобилей: {Car.GetTotalCars()}");
        }
    }

    public class Car
    {
        public string Brand;
        public string Model;
        public int Speed;

        private static int totalCarsCreated = 0;

        public Car()
        {
            Brand = "Unknown";
            Model = "Unknown";
            Speed = 0;
            totalCarsCreated++;
        }
        public Car(string brand, string model, int speed)
        {
            Brand = brand;
            Model = model;
            Speed = speed;
            totalCarsCreated++;
        }

        public static int GetTotalCars()
        {
            return totalCarsCreated;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Автомобиль: {Brand} {Model}, Скорость: {Speed} км/ч");
        }
    }

}

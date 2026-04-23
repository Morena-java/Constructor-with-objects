using System;
namespace period
{
    class Program
    {
        static void Main(string[] args)
        {

            Car car = new Car("Bm");
            Car car1 = new Car("Audi");
            Console.WriteLine(car.name);
            Console.WriteLine(car1.name);
           
        }
    }
    class Car
    {
        public string name;

        public Car(string name)
        {
            this.name = name;
        }
    }
}
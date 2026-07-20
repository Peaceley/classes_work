using System;
namespace Classes
{
    class Car
    {
        string model;
        int year;
        string color;
        static void Main(string[] args)
        {
            Car Ford = new Car();
            Ford.color = "Blue";
            Ford.model ="mustang";
            Ford.year = 1969;
            Console.WriteLine(Ford.color);

            
            
        }
    }
}
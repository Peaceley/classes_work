using System;
namespace Peace
{
    class Program
    {
        // static void MyMethod()
        // {
        //     Console.WriteLine("This is a method");
        // }

        // static void Main()
        // {
        //     MyMethod();
        // }


        static string Mypractice(string fname = "Emma")
        {
           string message = (fname + " " +"refnes");
           return message;
        }

        

        static void Main()
        {
            Console.WriteLine(Mypractice("Peace "));
            Console.WriteLine(Mypractice("Isaac "));
            Console.WriteLine(Mypractice());

        
        }



        ///a mehtod which adds two numbers
        /// 
        
        // static int Add(int a, int b)
        // {
        //     return a+b;
        // }

        // static void Main()
        // {
        //     Console.WriteLine(Add(90, 9));
        //     int result = Add(99, 9);
        //     Console.WriteLine(result);
            
        // }

        // static double Multiply(double a, double b, double c)
        // {
        //     return (a*b*c);
        // }

        // static void Main()
        // {
        //     double result = Multiply(7.33, 2.55, 0.9009);
        //     Console.WriteLine(Math.Round(result, 4));
            
        // }
    }
}
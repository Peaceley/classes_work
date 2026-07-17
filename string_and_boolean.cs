/*string text ="hello everyone";
Console.WriteLine(text.ToUpper());
Console.WriteLine(text.ToLower());

//interpolation

string surname = "Matovu";
string firstname ="Moses";
string name = $"my name is: {surname} {firstname}";
Console.WriteLine(name);

//access strings
string hname = "Joe Don";
Console.WriteLine(name[2]);*/

using System;
namespace myapp
{
    class Program
    {
        static void Main()
        {
         /*   string txt = "we are \"fine\" thank you";
            string txt1 ="it\'s my turn";
            string txt2 = "your \\ words";
            Console.WriteLine(txt);
            Console.WriteLine(txt1);
            Console.WriteLine(txt2);*/
            int myage =18;
            int votingage =25;
            int time = 20;
            string duration =(time>20)?"printed":"printing";//ternary
            Console.WriteLine(duration);
            Console.WriteLine(myage>votingage);//boolean
            if (myage > votingage)
            
            {
                Console.WriteLine("allowed");
                Console.WriteLine(myage>votingage);

                
            

            }
            else
            {
                Console.WriteLine("invalid");
            }
            int i=1;
            while (i < 5)
            {
                Console.WriteLine("print");
                i++;
            }
            int j=1;
            do
            {
                Console.WriteLine("output");
                j++;
            }
            while(j>5);
        for (int p = 0; p < 10; p++) 
      {
        if (p == 4) 
        {
            Console.WriteLine(p);
            continue;
        
            
        }
        

        }
        //arrays
        string [] cars ={"macbook","lenvo","dell","thinkpad","hp"};
        cars[1]="toshiba";

        //Console.WriteLine(cars);
        //for each ----(variable name,arrayname)
        foreach(string t in cars){
        Array.Sort(cars);
        Console.WriteLine(t);
        }
        int[] mynum={1,2,3,4,5};
        Console.WriteLine(mynum.Max());
        int[,] myintegers={{2,3,4,5},{7,8,9,0}};
        
        
        myintegers[0,3]=9;
        foreach(int s in myintegers)
            {
                 Console.WriteLine(s);
                
            }
        //Console.WriteLine(myintegers[0,3]);
       

    
    }
}
}
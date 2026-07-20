using System;
namespace Classes
{
    class array
    {
    
        static void Multiplyby(int[] nums)
        {
            foreach(int i in nums)
            {
                Console.WriteLine(i*2);
            }
        }
       
        
        static void Main(string[] args)
        {
            int [] nums={1,2,3,4,5,6,7,8,9};
            Multiplyby(nums);
            

            
            
        }
    }
}
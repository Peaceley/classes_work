using System;
namespace classes;
class Numbers
{
    public void Multiplyby(int[] nums)
        {
            foreach(int i in nums)
            {
                Console.WriteLine(i*2);
            }
        }


    public int Divisibleby(int [] nums)
        {
            int count = 0;

            foreach(int j in nums)
            {
                if (j % 5 == 0)
                {
                    count++;
                    
                }
            }

            return count;
            
        }

    public void divisibleby4(int [] nums)
    {
        foreach(int k in nums)
        {
            if(k%4 == 0)
            {
                Console.WriteLine(k);
            }
        }
    }
}   



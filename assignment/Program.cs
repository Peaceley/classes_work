using System;
using classes;
Numbers Num = new Numbers();

int [] nums={1,2,3,4,5,6,7,8,9,11,15,18,20,22,25};
Num.Multiplyby(nums);
Console.WriteLine("break.......");

Console.WriteLine(Num.Divisibleby(nums));
Console.WriteLine("break.......");
Num.divisibleby4(nums);
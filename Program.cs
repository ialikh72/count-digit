using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("enter limit:");
        int num = int.Parse(Console.ReadLine());  
        int count = 0;
        while (num != 0)
        { count++; 
          num = num / 10;
        }
           Console.WriteLine("number of digits: " + count);

    }
}

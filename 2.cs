using System;

class OddNumbers
{
    static void Main()
    {
        Console.WriteLine("Odd Numbers between 1 and 50");
        int num = 1;
        while (num <= 50)
        {
            if (num % 2 != 0)
            {
                Console.Write(num + " ");
            }
            num++;
        }
    }
}
using System;

class Countdown
{
    static void Main()
    {
        Console.WriteLine("Count Down from 10 to 1");
        for (int i = 10; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
    }
}

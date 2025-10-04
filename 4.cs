using System;

class SumOfSquares
{
    static void Main()
    {
        Console.WriteLine("Sum of Squares of first 10 natural numbers");
        int sumSquares = 0;

        for (int i = 1; i <= 10; i++)
        {
            sumSquares += (i * i);
        }

        Console.WriteLine("Sum of squares = " + sumSquares);
    }
}
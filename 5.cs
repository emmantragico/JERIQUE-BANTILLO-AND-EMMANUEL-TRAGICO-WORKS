using System;

class SumOddDigits
{
    static void Main()
    {
        Console.WriteLine("Sum of Odd Digits in a Number");
        int givenNum = 123456789;
        int sumOddDigits = 0;

        while (givenNum > 0)
        {
            int digit = givenNum % 10;
            if (digit % 2 != 0)
            {
                sumOddDigits += digit;
            }
            givenNum /= 10;
        }

        Console.WriteLine("Sum of odd digits = " + sumOddDigits);
    }
}
using System;

class Power
{
    static void Main()
    {
        Console.WriteLine("Power of a Number");
        int baseNum = 2, exp = 5;
        int result = 1;
        int counter = 1;

        do
        {
            result *= baseNum;
            counter++;
        } while (counter <= exp);

        Console.WriteLine(baseNum + " ^ " + exp + " = " + result);
    }
}
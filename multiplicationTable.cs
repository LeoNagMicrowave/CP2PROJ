using System;

public class MultiplicationTable
{
    public static void Main(string[] args)
    {
        Console.Write("Enter a number ");
        int number = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("The Table is");
for (int i = 1; i < 11; i++)
            Console.WriteLine(": " + number + "  x " + i + " = "  + number*i);
    }
}
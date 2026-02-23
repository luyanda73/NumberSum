using System;

class SumNumbers
{
    static void Main()
    {
        Console.Write("How many numbers do you want to add? ");
        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write("Enter number " + i + ": ");
            int num = int.Parse(Console.ReadLine());
            sum += num;
        }

        Console.WriteLine("The total sum is: " + sum);
    }
}
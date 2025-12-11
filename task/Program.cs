﻿class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть число:");
        
        string? a1 = Console.ReadLine();
        string? b1 = Console.ReadLine();

        int a = int.Parse(a1);
        int b = int.Parse(b1);
        {
            if (a > b)
            {
                Console.WriteLine("Перше число більше другого");
            }
            else if (a < b)
            {
                Console.WriteLine("Друге число більше першого");
            }
            else
            {
                Console.WriteLine("Числа рівні");
            }
        }
    }
}
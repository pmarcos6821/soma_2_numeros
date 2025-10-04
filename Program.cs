using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite o primeiro número:");
        double numero1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o segundo número:");
        double numero2 = Convert.ToDouble(Console.ReadLine());

        double soma = numero1 + numero2;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{numero1} + {numero2} = {soma}");
        Console.ResetColor();
    }
}

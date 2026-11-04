
class Program
{
    static void Main()
        double b = double.Parse(Console.ReadLine());
    {
        Console.Write("Ievadi kateti a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Ievadi kateti b: ");
        double c = Math.Sqrt(a * a + b * b);
        double S = a * b / 2;using System;
        double P = a + b + c;
        Console.WriteLine("Hipotenūza c = " + c);
        Console.WriteLine("Laukums S = " + S);
Console.WriteLine("Perimetrs P = " P);
    }
}


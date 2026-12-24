using System;
using System.Globalization;

class Program
{
    static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
                Environment.Exit(0);

            input = input.Replace(',', '.');
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && double.IsFinite(value))
                return value;

            Console.WriteLine("Введите число.");
        }
    }

    static double CalculateY(double x)
    {
        const double a = 3;
        const double b = 2;
        const double c = 1;

        double numerator = 3.0 / 7 * a * Math.Sin(x) + b;
        double denominator = Math.Abs(x * x * x) + c * Math.Sqrt(x * x + 1);
        return numerator / denominator;
    }

    static void Main(string[] args)
    {
        double x = ReadNumber("Введите x: ");
        double y = CalculateY(x);

        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y:G12}");
    }
}

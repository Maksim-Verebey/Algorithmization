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
                && double.IsFinite(value) && value >= 0)
                return value;

            Console.WriteLine("Введите неотрицательное число.");
        }
    }

    static double ToOunces(double grams)
    {
        const double gramsPerOunce = 28.3;
        return grams / gramsPerOunce;
    }

    static void Main(string[] args)
    {
        double grams = ReadNumber("Введите массу в граммах: ");
        double ounces = ToOunces(grams);

        Console.WriteLine($"Масса в унциях: {ounces:G12}");
    }
}

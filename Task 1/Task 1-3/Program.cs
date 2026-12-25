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

    static double CalculateWork(double current, double voltage, double time)
    {
        return voltage * current * time;
    }

    static void Main(string[] args)
    {
        double current = ReadNumber("Сила тока (А): ");
        double voltage = ReadNumber("Напряжение (В): ");
        double time = ReadNumber("Время (с): ");
        double work = CalculateWork(current, voltage, time);

        Console.WriteLine($"Работа тока: {work:G12} Дж");
    }
}

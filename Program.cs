using System;

class UnitConverter
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=============================");
            Console.WriteLine("       UNIT CONVERTER        ");
            Console.WriteLine("=============================");
            Console.WriteLine("1. Temperature");
            Console.WriteLine("2. Length");
            Console.WriteLine("3. Weight");
            Console.WriteLine("4. Speed");
            Console.WriteLine("5. Exit");
            Console.Write("\nSelect a category: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1": ConvertTemperature(); break;
                case "2": ConvertLength(); break;
                case "3": ConvertWeight(); break;
                case "4": ConvertSpeed(); break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Press any key to try again...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void ConvertTemperature()
    {
        Console.Clear();
        Console.WriteLine("=== Temperature Conversion ===");
        Console.WriteLine("1. Celsius to Fahrenheit");
        Console.WriteLine("2. Fahrenheit to Celsius");
        Console.WriteLine("3. Celsius to Kelvin");
        Console.WriteLine("4. Kelvin to Celsius");
        Console.Write("\nSelect: ");
        string option = Console.ReadLine()?.Trim() ?? "";
        double value = ReadDouble("Enter value: ");
        double result;

        switch (option)
        {
            case "1":
                result = (value * 9 / 5) + 32;
                Console.WriteLine($"{value}°C = {result:F2}°F");
                break;
            case "2":
                result = (value - 32) * 5 / 9;
                Console.WriteLine($"{value}°F = {result:F2}°C");
                break;
            case "3":
                result = value + 273.15;
                Console.WriteLine($"{value}°C = {result:F2}K");
                break;
            case "4":
                result = value - 273.15;
                Console.WriteLine($"{value}K = {result:F2}°C");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        Pause();
    }

    static void ConvertLength()
    {
        Console.Clear();
        Console.WriteLine("=== Length Conversion ===");
        Console.WriteLine("1. Kilometers to Miles");
        Console.WriteLine("2. Miles to Kilometers");
        Console.WriteLine("3. Meters to Feet");
        Console.WriteLine("4. Feet to Meters");
        Console.WriteLine("5. Centimeters to Inches");
        Console.WriteLine("6. Inches to Centimeters");
        Console.Write("\nSelect: ");
        string option = Console.ReadLine()?.Trim() ?? "";
        double value = ReadDouble("Enter value: ");
        double result;

        switch (option)
        {
            case "1":
                result = value * 0.621371;
                Console.WriteLine($"{value} km = {result:F4} miles");
                break;
            case "2":
                result = value / 0.621371;
                Console.WriteLine($"{value} miles = {result:F4} km");
                break;
            case "3":
                result = value * 3.28084;
                Console.WriteLine($"{value} m = {result:F4} ft");
                break;
            case "4":
                result = value / 3.28084;
                Console.WriteLine($"{value} ft = {result:F4} m");
                break;
            case "5":
                result = value / 2.54;
                Console.WriteLine($"{value} cm = {result:F4} in");
                break;
            case "6":
                result = value * 2.54;
                Console.WriteLine($"{value} in = {result:F4} cm");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        Pause();
    }

    static void ConvertWeight()
    {
        Console.Clear();
        Console.WriteLine("=== Weight Conversion ===");
        Console.WriteLine("1. Kilograms to Pounds");
        Console.WriteLine("2. Pounds to Kilograms");
        Console.WriteLine("3. Grams to Ounces");
        Console.WriteLine("4. Ounces to Grams");
        Console.Write("\nSelect: ");
        string option = Console.ReadLine()?.Trim() ?? "";
        double value = ReadDouble("Enter value: ");
        double result;

        switch (option)
        {
            case "1":
                result = value * 2.20462;
                Console.WriteLine($"{value} kg = {result:F4} lbs");
                break;
            case "2":
                result = value / 2.20462;
                Console.WriteLine($"{value} lbs = {result:F4} kg");
                break;
            case "3":
                result = value * 0.035274;
                Console.WriteLine($"{value} g = {result:F4} oz");
                break;
            case "4":
                result = value / 0.035274;
                Console.WriteLine($"{value} oz = {result:F4} g");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        Pause();
    }

    static void ConvertSpeed()
    {
        Console.Clear();
        Console.WriteLine("=== Speed Conversion ===");
        Console.WriteLine("1. km/h to mph");
        Console.WriteLine("2. mph to km/h");
        Console.WriteLine("3. m/s to km/h");
        Console.WriteLine("4. km/h to m/s");
        Console.Write("\nSelect: ");
        string option = Console.ReadLine()?.Trim() ?? "";
        double value = ReadDouble("Enter value: ");
        double result;

        switch (option)
        {
            case "1":
                result = value * 0.621371;
                Console.WriteLine($"{value} km/h = {result:F4} mph");
                break;
            case "2":
                result = value / 0.621371;
                Console.WriteLine($"{value} mph = {result:F4} km/h");
                break;
            case "3":
                result = value * 3.6;
                Console.WriteLine($"{value} m/s = {result:F4} km/h");
                break;
            case "4":
                result = value / 3.6;
                Console.WriteLine($"{value} km/h = {result:F4} m/s");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        Pause();
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value))
                return value;
            Console.WriteLine("Invalid number. Try again.");
        }
    }

    static void Pause()
    {
        Console.Write("\nPress any key to go back...");
        Console.ReadKey();
    }
}

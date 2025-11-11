using System;

// Using top-level statements, the code runs directly.
string? continueChoice;

do
{
    // 1. Display the menu
    Console.WriteLine("Choose the temperature scale to convert from:");
    Console.WriteLine("1. Celsius");
    Console.WriteLine("2. Fahrenheit");
    Console.Write("Enter your choice: ");
    string? choiceInput = Console.ReadLine();

    Console.WriteLine(); // Add a blank line for cleaner output

    // 2. Process the user's choice
    if (choiceInput == "1")
    {
        // --- Celsius to Fahrenheit ---
        Console.Write("Enter the temperature in Celsius: ");
        string? tempInput = Console.ReadLine();

        // Use double.TryParse for safe parsing
        if (double.TryParse(tempInput, out double celsius))
        {
            // Formula: F = (C * 9/5) + 32
            double fahrenheit = (celsius * 9.0 / 5.0) + 32;

            // Display result, using Math.Round() to match your example output (e.g., 77 not 77.0)
            Console.WriteLine($"\n{celsius}°C is equal to {Math.Round(fahrenheit)}°F.");
        }
        else
        {
            Console.WriteLine("Invalid temperature. Please enter a number.");
        }
    }
    else if (choiceInput == "2")
    {
        // --- Fahrenheit to Celsius ---
        Console.Write("Enter the temperature in Fahrenheit: ");
        string? tempInput = Console.ReadLine();

        if (double.TryParse(tempInput, out double fahrenheit))
        {
            // Formula: C = (F - 32) * 5/9
            double celsius = (fahrenheit - 32) * 5.0 / 9.0;

            // Display result, using Math.Round() to match your example output (e.g., 37 not 37.0)
            Console.WriteLine($"\n{fahrenheit}°F is equal to {Math.Round(celsius)}°C.");
        }
        else
        {
            Console.WriteLine("Invalid temperature. Please enter a number.");
        }
    }
    else
    {
        Console.WriteLine("Invalid choice. Please select 1 or 2.");
    }

    // 3. Ask to continue
    Console.Write("\nDo you want to convert another temperature? (Y/N): ");
    continueChoice = Console.ReadLine();

} while (continueChoice?.ToUpper() == "Y"); // Loop while user types 'Y' or 'y'

// 4. Exit message
Console.WriteLine("\nThank you for using the temperature converter!");
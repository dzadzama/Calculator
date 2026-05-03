Console.WriteLine("Calculator");
Console.WriteLine();

while (true)
{
    Console.Write("Enter first number: ");
    string input1 = Console.ReadLine();

    if (!double.TryParse(input1, out double num1))
    {
        Console.WriteLine("Invalid input. Please enter a number.");
        continue;
    }

    Console.Write("Enter second number: ");
    string input2 = Console.ReadLine();

    if (!double.TryParse(input2, out double num2))
    {
        Console.WriteLine("Invalid input. Please enter a number.");
        continue;
    }

    Console.WriteLine();
    Console.WriteLine("Choose operation:");
    Console.WriteLine("  1. (+)");
    Console.WriteLine("  2. (-)");
    Console.WriteLine("  3. (*)");
    Console.WriteLine("  4. (/)");
    Console.WriteLine("  5. Exit");
    Console.Write("Your choice (1-5): ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Result: {num1 + num2}");
            break;
        case "2":
            Console.WriteLine($"Result: {num1 - num2}");
            break;
        case "3":
            Console.WriteLine($"Result: {num1 * num2}");
            break;
        case "4":
            if (num2 == 0)
                Console.WriteLine("Error: Cannot divide by zero.");
            else
                Console.WriteLine($"Result: {num1 / num2}");
            break;
        case "5":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice. Please enter 1-5.");
            break;
    }

    Console.WriteLine();
}










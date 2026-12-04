Console.Write("Enter num1: ");
    double a = double.TryParse(Console.ReadLine(), out double parseda) ? parseda : 0;

    Console.Write("Enter operator (+, -, *, /, %): ");
    string op = Console.ReadLine();

    Console.Write("Enter num2: ");
    double b = double.TryParse(Console.ReadLine(), out double parsedb) ? parsedb : 0;

    double result = 0;

    switch (op)
    {
            case "+":
                result = a + b;
                break;

            case "-":
                result = a - b;
                break;

            case "*":
                result = a * b;
                break;

            case "/":
                result = a / b;
                break;

            case "%":
                result = a % b;
                break;

            default:
                Console.WriteLine("Error");
                return;
    }

        Console.WriteLine($"Result Op: {result}");

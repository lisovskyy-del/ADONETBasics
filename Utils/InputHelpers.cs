namespace MainProgram.Utils;

internal class InputHelpers
{
    public static string StringInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("\nInvalid input. Please enter a string.");
        }
    }

    public static int IntInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int result))
            {
                return result;
            }

            Console.WriteLine("\nInvalid input. Please enter a number.");
        }
    }

    public static bool BoolInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input != null)
            {
                input = input.Trim().ToLower();

                if (input == "true" || input == "t" || input == "yes" || input == "y" || input == "1")
                    return true;

                if (input == "false" || input == "f" || input == "no" || input == "n" || input == "0")
                    return false;
            }

            Console.WriteLine("\nInvalid input. Please enter a boolean value (true/false, yes/no, 1/0).");
        }
    }
}

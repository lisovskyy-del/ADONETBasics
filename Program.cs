using MainProgram.Utils;

namespace MainProgram;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\nChoose level:\n");
            Console.WriteLine("1. Level 1 (Task 1-3)");
            Console.WriteLine("2. Level 2 (Task 1-3)");
            Console.WriteLine("3. Level 3");
            Console.WriteLine("0. Exit");
            string? input = InputHelpers.StringInput("\nYour choice: ");

            if (int.TryParse(input, out int userChoice))
            {
                if (userChoice == 0)
                {
                    Console.WriteLine("\nExitting...");
                    return;
                }
                else if (userChoice == 1)
                {
                    Level1.Run();
                }
                else if (userChoice == 2)
                {
                    Level2.Run();
                }
                else if (userChoice == 3)
                {
                    Level3.Run();
                }
                else
                {
                    Console.WriteLine("\nInvalid choice! Enter a digit between 0-3!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Enter a digit!");
            }
        }
    }
}
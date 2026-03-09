using System.Collections.Concurrent;
using System.Data;

namespace MainProgram;

internal class Level1
{
    public static void Run()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString("AcademyDB")
            ?? throw new InvalidOperationException("Connection string 'AcademyDB' not found.");

        try
        {
            Console.WriteLine("\nTask 1 start:\n");

            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            Console.WriteLine("\nConnection is stable!");

            Console.WriteLine("\nTask 1 end");

            Console.WriteLine("\nTask 2 start:\n");

            using SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Users", connection);
            object? countResult = countCmd.ExecuteScalar();
            int totalUsers = Convert.ToInt32(countResult);
            Console.WriteLine($"\nAmount of users: {totalUsers}");

            Console.WriteLine("\nTask 2 end");

            Console.WriteLine("\nTask 3 start:\n");

            string userInput = InputHelpers.StringInput("\nEnter product name: ");

            using SqlCommand command = new SqlCommand("SELECT * FROM Products WHERE Name = @name", connection);

            command.Parameters.Add("@name", SqlDbType.NVarChar).Value = userInput.Trim();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(reader.GetString(0));
            }

            Console.WriteLine("\nTask 3 end");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"\nError: {ex}");
        }
    }
}

using System.Data;

namespace MainProgram;

internal class Level3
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
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            Console.WriteLine("\nConnection is stable!");

            while (true)
            {
                Console.WriteLine("\nTodo list:\n");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. Show list");
                Console.WriteLine("3. Mark task as completed");
                Console.WriteLine("4. Remove all");
                Console.WriteLine("0. Exit");
                string? input = InputHelpers.StringInput("\nYour choice: ");

                if (int.TryParse(input, out int userChoice))
                {
                    if (userChoice == 0)
                    {
                        Console.WriteLine("\nExitting...");
                        break;
                    }
                    else if (userChoice == 1)
                    {
                        string title = InputHelpers.StringInput("Enter task title: ");
                        bool isCompleted = InputHelpers.BoolInput("Is the task completed? (yes/no): ");

                        using SqlCommand command = new SqlCommand(
                            "INSERT INTO Tasks (Title, IsCompleted) VALUES (@title, @isCompleted); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            connection
                        );

                        command.Parameters.Add("@title", SqlDbType.NVarChar, 255).Value = title;
                        command.Parameters.Add("@isCompleted", SqlDbType.Bit).Value = isCompleted;

                        int newId = Convert.ToInt32(command.ExecuteScalar());
                        Console.WriteLine($"New task created with Id = {newId}");
                    }
                    else if (userChoice == 2)
                    {
                        List<TaskItem> tasks = new List<TaskItem>();

                        using SqlCommand command = new SqlCommand("SELECT Id, Title, IsCompleted, CreatedAt FROM Tasks ORDER BY CreatedAt", connection);
                        using SqlDataReader reader = command.ExecuteReader();

                        int idOrd = reader.GetOrdinal("Id");
                        int titleOrd = reader.GetOrdinal("Title");
                        int isCompletedOrd = reader.GetOrdinal("IsCompleted");
                        int createdAtOrd = reader.GetOrdinal("CreatedAt");

                        while (reader.Read())
                        {
                            TaskItem taskItem = new TaskItem
                            {
                                Id = reader.GetInt32(idOrd),
                                Title = reader.GetString(titleOrd),
                                IsCompleted = reader.GetBoolean(isCompletedOrd),
                                CreatedAt = reader.GetDateTime(createdAtOrd)
                            };
                            tasks.Add(taskItem);
                        }

                        foreach (var t in tasks)
                        {
                            Console.WriteLine(t);
                        }
                    }
                    else if (userChoice == 3)
                    {
                        int id = InputHelpers.IntInput("\nEnter task id to mark as completed: ");

                        using SqlCommand command = new SqlCommand("UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id", connection);
                        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

                        int rows = command.ExecuteNonQuery();
                        Console.WriteLine(rows > 0 ? "Task marked as completed." : "Task not found.");
                    }
                    else if (userChoice == 4)
                    {
                        using SqlCommand command = new SqlCommand("DELETE FROM Tasks; DBCC CHECKIDENT ('Tasks', RESEED, 0);", connection);
                        int rows = command.ExecuteNonQuery();
                        Console.WriteLine($"{rows} task(s) removed.");
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid choice! Enter a digit between 0-4!");
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid input! Enter a digit!");
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"\nError: {ex}");
        }
    }
}

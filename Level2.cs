using Microsoft.Extensions.Configuration;
using System.Data;

namespace MainProgram;

internal class Level2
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

            // task 1 і 2 в одному
            Console.WriteLine("\nTask 1 start:\n");

            List<Product> products = new List<Product>();

            using SqlCommand command = new SqlCommand("SELECT Id, Name, Price, IsAvailable FROM Products", connection);
            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("\nProducts are empty.");
            }

            int idOrd = reader.GetOrdinal("Id");
            int nameOrd = reader.GetOrdinal("Name");
            int priceOrd = reader.GetOrdinal("Price");
            int isAvailableOrd = reader.GetOrdinal("IsAvailable");
            
            while (reader.Read())
            {
                Product product = new Product
                {
                    Id = reader.GetInt32(idOrd),
                    Name = reader.IsDBNull(nameOrd) ? null : reader.GetString(nameOrd),
                    Price = reader.IsDBNull(priceOrd) ? null : reader.GetDecimal(priceOrd),
                    IsAvailable = reader.GetBoolean(isAvailableOrd)
                };
                products.Add(product);
            }

            foreach (var p in products)
            {
                Console.WriteLine(p);
            }

            Console.WriteLine("\nTask 1 end\n");

            Console.WriteLine("\nTask 3 start:\n");

            Level2 repo = new Level2();  // створюємо об’єкт
            List<Product> cheapProducts = GetProductsByPrice(1000m);

            foreach (var p in cheapProducts)
            {
                Console.WriteLine(p);
            }

            Console.WriteLine("\nTask 3 end\n");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"\nError: {ex}");
        }
    }

    public static List<Product> GetProductsByPrice(decimal maxPrice)
    {
        List<Product> products = new List<Product>();

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString("AcademyDB")
            ?? throw new InvalidOperationException("Connection string 'AcademyDB' not found.");

        using SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        using SqlCommand command = new SqlCommand("SELECT Id, Name, Price, IsAvailable FROM Products WHERE Price <= @maxPrice", connection);

        // Параметр для безпеки
        command.Parameters.Add("@maxPrice", SqlDbType.Decimal).Value = maxPrice;

        using SqlDataReader reader = command.ExecuteReader();

        int idOrd = reader.GetOrdinal("Id");
        int nameOrd = reader.GetOrdinal("Name");
        int priceOrd = reader.GetOrdinal("Price");
        int isAvailableOrd = reader.GetOrdinal("IsAvailable");

        while (reader.Read())
        {
            Product product = new Product
            {
                Id = reader.GetInt32(idOrd),
                Name = reader.IsDBNull(nameOrd) ? null : reader.GetString(nameOrd),
                Price = reader.IsDBNull(priceOrd) ? null : reader.GetDecimal(priceOrd),
                IsAvailable = reader.GetBoolean(isAvailableOrd)
            };
            products.Add(product);
        }

        return products;
    }
}

/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books";

    SqlCommand command = new SqlCommand(query, connection);

    SqlDataReader reader = command.ExecuteReader();

    while (reader.Read())
    {
        Console.WriteLine(
            $"{reader["Id"]} | {reader["Title"]} | " +
            $"{reader["Category"]} | {reader["AvailableCopies"]}"
        );
    }

    reader.Close();
    connection.Close();
}*/


//------------------------------------------------------------------------------------------------------------
//Dapper Exercises


/*using Dapper;
using Microsoft.Data.SqlClient;
using LibraryDapper;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books";

    var books = connection.Query<Book>(query);

    foreach (var book in books)
    {
        Console.WriteLine(
            $"{book.Id} | {book.Title} | " +
            $"{book.Category} | {book.AvailableCopies}"
        );
    }

    connection.Close();
}*/


/*using Dapper;
using Microsoft.Data.SqlClient;
using LibraryDapper;

string connectionString = @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    Console.Write("Enter Book ID: ");
    int id = Convert.ToInt32(Console.ReadLine());

    string query = "SELECT * FROM Books WHERE Id = @Id";

    Book? book = connection.QueryFirstOrDefault<Book>(
        query,
        new { Id = id }
    );

    if (book != null)
    {
        Console.WriteLine($"ID: {book.Id}");
        Console.WriteLine($"Title: {book.Title}");
        Console.WriteLine($"Category: {book.Category}");
        Console.WriteLine($"Available Copies: {book.AvailableCopies}");
    }
    else
    {
        Console.WriteLine("Book not found");
    }

    connection.Close();
}*/


/*using Dapper;
using Microsoft.Data.SqlClient;

string connectionString = @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    // INSERT
    string insertQuery = @"INSERT INTO Books
                           (Title, Category, AvailableCopies)
                           VALUES (@Title, @Category, @Copies)";

    int insertedRows = connection.Execute(insertQuery, new
    {
        Title = "Computer Networks",
        Category = "Technology",
        Copies = 4
    });

    Console.WriteLine($"Inserted rows: {insertedRows}");

    // UPDATE
    string updateQuery = @"UPDATE Books
                           SET AvailableCopies = @Copies
                           WHERE Title = @Title";

    int updatedRows = connection.Execute(updateQuery, new
    {
        Copies = 9,
        Title = "Computer Networks"
    });

    Console.WriteLine($"Updated rows: {updatedRows}");

    connection.Close();
}*/

/*using Dapper;
using Microsoft.Data.SqlClient;

string connectionString = @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    Console.Write("Enter Book ID to delete: ");
    int id = Convert.ToInt32(Console.ReadLine());

    string query = "DELETE FROM Books WHERE Id = @Id";

    int rows = connection.Execute(query, new { Id = id });

    if (rows > 0)
    {
        Console.WriteLine("Book deleted successfully");
    }
    else
    {
        Console.WriteLine("Book not found");
    }

    connection.Close();
}*/


using Dapper;
using Microsoft.Data.SqlClient;
using LibraryDapper;

string connectionString = @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    await connection.OpenAsync();

    // READ
    string selectQuery = "SELECT * FROM Books";

    var books = await connection.QueryAsync<Book>(selectQuery);

    Console.WriteLine("All Books:");

    foreach (var book in books)
    {
        Console.WriteLine(
            $"{book.Id} | {book.Title} | {book.Category} | {book.AvailableCopies}"
        );
    }

    // INSERT
    string insertQuery = @"INSERT INTO Books
                           (Title, Category, AvailableCopies)
                           VALUES (@Title, @Category, @Copies)";

    int rows = await connection.ExecuteAsync(insertQuery, new
    {
        Title = "Nature Guide",
        Category = "Science",
        Copies = 3
    });

    Console.WriteLine($"Inserted rows: {rows}");

    connection.Close();
}
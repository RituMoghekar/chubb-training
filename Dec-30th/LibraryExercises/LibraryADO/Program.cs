/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    Console.WriteLine("Connection opened successfully");

    connection.Close();

    Console.WriteLine("Connection closed successfully");
}*/


/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.Write("Enter category: ");
string category = Console.ReadLine() ?? "";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books WHERE Category = @category";

    SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@category", category);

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


/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = @"INSERT INTO Books (Title, Category, AvailableCopies)
                     VALUES (@title, @category, @copies)";

    SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@title", "Data Structures");
    command.Parameters.AddWithValue("@category", "Technology");
    command.Parameters.AddWithValue("@copies", 5);

    int rows = command.ExecuteNonQuery();

    Console.WriteLine("Affected rows: " + rows);

    connection.Close();
}*/


/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

int bookId = 7;

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    // Update book

    string updateQuery =
        "UPDATE Books SET AvailableCopies = @copies WHERE Id = @id";

    SqlCommand updateCommand =
        new SqlCommand(updateQuery, connection);

    updateCommand.Parameters.AddWithValue("@copies", 7);
    updateCommand.Parameters.AddWithValue("@id", bookId);

    int updatedRows = updateCommand.ExecuteNonQuery();

    Console.WriteLine("Updated rows: " + updatedRows);

    // Delete book

    string deleteQuery =
        "DELETE FROM Books WHERE Id = @id";

    SqlCommand deleteCommand =
        new SqlCommand(deleteQuery, connection);

    deleteCommand.Parameters.AddWithValue("@id", bookId);

    int deletedRows = deleteCommand.ExecuteNonQuery();

    Console.WriteLine("Deleted rows: " + deletedRows);

    connection.Close();
}*/

/*using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT COUNT(*) FROM Books";

    SqlCommand command = new SqlCommand(query, connection);

    int totalBooks = Convert.ToInt32(command.ExecuteScalar());

    Console.WriteLine("Total books: " + totalBooks);

    connection.Close();
}*/


using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    // First attempt - successful transaction
    BorrowBook(connection);

    // Second attempt - duplicate loan code
    BorrowBook(connection);

    // Verify final stock
    string query =
        "SELECT AvailableCopies FROM Books WHERE Id = @id";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@id", 1);

    int stock = Convert.ToInt32(command.ExecuteScalar());

    Console.WriteLine("Final available copies: " + stock);

    connection.Close();
}

void BorrowBook(SqlConnection connection)
{
    using SqlTransaction transaction = connection.BeginTransaction();

    try
    {
        // Step 1: Reduce available copies

        string updateQuery = @"UPDATE Books
                               SET AvailableCopies = AvailableCopies - 1
                               WHERE Id = @id AND AvailableCopies > 0";

        using SqlCommand updateCommand =
            new SqlCommand(updateQuery, connection, transaction);

        updateCommand.Parameters.AddWithValue("@id", 1);

        int rows = updateCommand.ExecuteNonQuery();

        // Check whether stock was reduced

        if (rows == 0)
        {
            Console.WriteLine("Book not available or out of stock");

            transaction.Rollback();
            return;
        }

        // Step 2: Insert loan

        string insertQuery = @"INSERT INTO BookLoans
                               (LoanCode, BookId, Borrower)
                               VALUES (@code, @bookId, @borrower)";

        using SqlCommand insertCommand =
            new SqlCommand(insertQuery, connection, transaction);

        insertCommand.Parameters.AddWithValue("@code", "L003");
        insertCommand.Parameters.AddWithValue("@bookId", 1);
        insertCommand.Parameters.AddWithValue("@borrower", "Anil");

        insertCommand.ExecuteNonQuery();

        // Step 3: Save both operations

        transaction.Commit();

        Console.WriteLine("Transaction committed");
    }
    catch (SqlException ex)
    {
        transaction.Rollback();

        Console.WriteLine("Transaction rolled back");
        Console.WriteLine("Error: " + ex.Message);
    }
}
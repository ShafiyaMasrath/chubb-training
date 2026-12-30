using ConsoleApp1;
using Dapper;
using Microsoft.Data.SqlClient;

string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

/*using (SqlConnection con = new SqlConnection(connectionString))
{
    con.Open();

    string query = "SELECT * FROM Books";

    var books = con.Query<Book>(query);

    foreach (var book in books)
    {
        Console.WriteLine(book.Id);
        Console.WriteLine(book.Title);
        Console.WriteLine(book.Category);
        Console.WriteLine(book.AvailableCopies);
    }
}*/
using (SqlConnection con = new SqlConnection(connectionString))
{
    /*con.Open();

    Console.WriteLine("Enter Book ID:");
    int id = Convert.ToInt32(Console.ReadLine());

    string query = "SELECT * FROM Books WHERE Id = @Id";

    var book = con.QueryFirstOrDefault<Book>(
        query, new { Id = id });

    if (book != null)
    {
        Console.WriteLine("Book ID: " + book.Id);
        Console.WriteLine("Title: " + book.Title);
        Console.WriteLine("Category: " + book.Category);
        Console.WriteLine("Available Copies: " + book.AvailableCopies);
    }
    else
    {
        Console.WriteLine("Book not found!");
    }
    string insertQuery = @"INSERT INTO Books
(Title, Category, AvailableCopies)
VALUES (@Title, @Category, @AvailableCopies)";

    int result = con.Execute(insertQuery, new
    {
        Title = "Computer Networks",
        Category = "Technology",
        AvailableCopies = 4
    });

    Console.WriteLine(result + " row inserted");
    string updateQuery = @"UPDATE Books
SET AvailableCopies = @Copies
WHERE Id = @Id";

    int updated = con.Execute(updateQuery, new
    {
        Copies = 9,
        Id = 5
    });

    Console.WriteLine(updated + " row updated");
    string deleteQuery = "DELETE FROM Books WHERE Id = @Id";

    int deleted = con.Execute(deleteQuery, new
    {
        Id = 5
    });

    Console.WriteLine(deleted + " row deleted");*/
    await con.OpenAsync();

    // Display books
    string selectQuery = "SELECT * FROM Books";

    var books = await con.QueryAsync<Book>(selectQuery);

    foreach (var book in books)
    {
        Console.WriteLine(book.Id);
        Console.WriteLine(book.Title);
        Console.WriteLine(book.Category);
        Console.WriteLine(book.AvailableCopies);
    }

    // Insert new book
    string insertQuery = @"INSERT INTO Books
    (Title, Category, AvailableCopies)
    VALUES (@Title, @Category, @AvailableCopies)";

    int result = await con.ExecuteAsync(insertQuery, new
    {
        Title = "Nature Guide",
        Category = "Science",
        AvailableCopies = 3
    });

    Console.WriteLine(result + " book inserted!");
}
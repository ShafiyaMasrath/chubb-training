using Microsoft.Data.SqlClient;
using System;

class Program
{
    static void Main()
    {
        string connectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        //Console.Write("Enter category: ");
        //string category = Console.ReadLine() ?? "";
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();

            Console.WriteLine("Database connected successfully!");


            string query1 = "SELECT * FROM Books";
            string query2 =
        "SELECT * FROM Books WHERE Category = @Category";
            string query3 =
    "INSERT INTO Books (Title, Category, AvailableCopies) " +
    "VALUES (@Title, @Category, @AvailableCopies)";

            string query4 = "UPDATE Books SET AvailableCopies = @Copies WHERE Title = @Title";
            string query5 = "DELETE FROM Books WHERE Title = @Title";
            string query6 = "SELECT COUNT(*) FROM Books";



            using (SqlTransaction transaction = con.BeginTransaction())
            {
                try
                {
                    // Step 1: Check available copies
                    string checkQuery = @"SELECT AvailableCopies 
                                  FROM Books 
                                  WHERE BookID = 1";

                    SqlCommand checkCmd = new SqlCommand(
                        checkQuery, con, transaction);

                    int availableCopies = (int)checkCmd.ExecuteScalar();

                    if (availableCopies <= 0)
                    {
                        throw new Exception("No copies available!");
                    }

                    // Step 2: Reduce available copies
                    string updateQuery = @"UPDATE Books 
                                   SET AvailableCopies = AvailableCopies - 1 
                                   WHERE BookID = 1";

                    SqlCommand updateCmd = new SqlCommand(
                        updateQuery, con, transaction);

                    updateCmd.ExecuteNonQuery();

                    // Step 3: Insert loan record
                    string insertQuery = @"INSERT INTO BookLoans
                                   (LoanCode, BookID, Borrower)
                                   VALUES
                                   (@LoanCode, @BookID, @Borrower)";

                    SqlCommand insertCmd = new SqlCommand(
                        insertQuery, con, transaction);

                    insertCmd.Parameters.AddWithValue("@LoanCode", "L003");
                    insertCmd.Parameters.AddWithValue("@BookID", 1);
                    insertCmd.Parameters.AddWithValue("@Borrower", "Anil");

                    insertCmd.ExecuteNonQuery();

                    // Step 4: Commit transaction
                    transaction.Commit();

                    Console.WriteLine("Book borrowed successfully!");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    Console.WriteLine("Transaction failed!");
                    Console.WriteLine(ex.Message);

                }
            }
        }
    }
    }

                //int count = Convert.ToInt32(cmd.ExecuteScalar());

                //Console.WriteLine("Total Books: " + count)
                //cmd.Parameters.AddWithValue("@Title", "Data Structures");
                //cmd.Parameters.AddWithValue("@Copies", 15);
                //cmd.Parameters.AddWithValue("@Title", "Data Structures");
                // cmd.Parameters.AddWithValue("@Category", category);
                // cmd.Parameters.AddWithValue("@Title", "Data Structures");

                //cmd.Parameters.AddWithValue("@Category", "Technology");

                //cmd.Parameters.AddWithValue("@AvailableCopies", 5);
                //int rows = cmd.ExecuteNonQuery();

                //Console.WriteLine("Rows affected: " + rows);

                // Console.WriteLine("Book inserted successfully!");
                /*using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    bool found = false;

                    while (reader.Read())
                    {
                        found = true;

                        Console.WriteLine("Book ID: " + reader["Id"]);
                        Console.WriteLine("Title: " + reader["Title"]);
                        Console.WriteLine("Category: " + reader["Category"]);
                        Console.WriteLine("Available Copies: " +
                                          reader["AvailableCopies"]);

                        Console.WriteLine("------------------");
                    }
                    if (!found)
                    {
                        Console.WriteLine("No books found in this category.");
                    }
                     while (reader.Read())
                     {
                         Console.WriteLine("Book ID: " + reader["Id"]);
                         Console.WriteLine("Title: " + reader["Title"]);
                         Console.WriteLine("Category: " + reader["Category"]);
                         Console.WriteLine("Available Copies: " + reader["AvailableCopies"]);

                         Console.WriteLine("----------------------");
                     }*/

            

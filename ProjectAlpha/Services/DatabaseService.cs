using System.Globalization;
using Microsoft.Data.Sqlite;
using ProjectAlpha.Models;

namespace ProjectAlpha.Services
{
    /// <summary>
    /// SQLite implementation of <see cref="IDatabaseService"/> using parameteriyed queries
    /// to prevent SQL injection and ensure locale-independent date storage.
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private const string ConnectionString = "Data Source=expenses.db";
        private const string DateFormat = "dd-MM-yyyy HH:mm:ss";
        /// <summary>
        /// Initialiyes the local SQLite database file and creates the Expenses table if missing.
        /// </summary>
        public DatabaseService()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Expenses (               
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Amount REAL NOT NULL,
                    Category TEXT NOT NULL,
                    Date TEXT NOT NULL
                    );

                """;
            command.ExecuteNonQuery();
        }
        public List<ExpenseItem> GetAllExpenses()
        {
            var list = new List<ExpenseItem>();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            var commmand = connection.CreateCommand();
            commmand.CommandText = "SELECT Id, Title, Amount, Category, Date FROM Expenses ORDER BY Id DESC";
            using var reader = commmand.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ExpenseItem
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Amount = reader.GetDecimal(2),
                    Category = reader.GetString(3),
                    //Parse using InvariantCulture so regional system settings never break stored dates
                    Date = DateTime.ParseExact(reader.GetString(4),DateFormat,CultureInfo.InvariantCulture)
                });
            }
            return list;
        }
        public void AddExpense(ExpenseItem item)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Expenses (Title, Amount, Category, Date)
                VALUES ($title, $amount, $category, $date);
                """;
            command.Parameters.AddWithValue("$title", item.Title);
            command.Parameters.AddWithValue("$amount", item.Amount);
            command.Parameters.AddWithValue("$category", item.Category);
            command.Parameters.AddWithValue("$date", item.Date.ToString(DateFormat,CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }
        public void DeleteExpense(int id)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Expenses WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

    }
}

using ProjectAlpha.Models;

namespace ProjectAlpha.Services
{
    /// <summary>
    /// Defines data persistance operations so ViewModels remain decoupled from SQLite
    /// and can be unit-tested using in-memory fakes.
    /// </summary>
    public interface IDatabaseService
    {
        List<ExpenseItem> GetAllExpenses();
        void AddExpense(ExpenseItem item);
        void DeleteExpense(int id);
    }
}
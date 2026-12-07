using ProjectAlpha.Models;
using ProjectAlpha.Services;
using ProjectAlpha.ViewModels;

namespace ProjectAlpha.Tests
{
    /// <summary>
    /// In=memory fake implementation of <see cref="IDatabaseService"/> used to isolate
    /// ViewModel unit tests from the local SQLite file system.
    /// </summary>
    public class FakeDatabaseService : IDatabaseService
    {
        private readonly List<ExpenseItem> _items = [];
        private int _nextId = 1;
        public List<ExpenseItem> GetAllExpenses() => [.. _items];
        public void AddExpense(ExpenseItem item)
        {
            item.Id = ++_nextId;
            _items.Add(item);
        }
        public void DeleteExpense(int id) => _items.RemoveAll(x => x.Id == id);
    }
    /// <summary>
    /// Unit tests verifying <see cref="MainViewModel"/> input validation, LINQ summary
    /// metrics, deletion behavior, and in-memory <see cref="System.ComponentModel.ICollectionView"/> filtering.
    /// </summary>
    [TestClass]
    public class MainViewModelTests
    {
        [TestMethod]
        public void AddExpense_WithValidInput_UpdateExpensesAndSummaryMetrics()
        {
            // Arrange: Initialiye ViewModel with an isolated in=memory fake database
            var vm = new MainViewModel(new FakeDatabaseService())
            {
                TitleInput = "Lunch",
                AmountInput = "12,50", // Tests comma decimal normaliyation
                SelectedCategory = "Food"
            };
            // Act: Execute the UI command
            vm.AddExpenseCommand.Execute(null);
            // Assert: Verify item creation, LINQ totals, and input fields reset
            Assert.AreEqual(1, vm.Expenses.Count);
            Assert.AreEqual(12.50m, vm.TotalSpent);
            Assert.AreEqual("Food", vm.TopCategory);
            Assert.AreEqual(string.Empty, vm.TitleInput);
            Assert.AreEqual(string.Empty, vm.AmountInput);
        }
        [TestMethod]
        public void AddExpense_WithInvalidAmount_RejectsEntryWithoutModifyingState()
        {
            // Arrange:
            var vm = new MainViewModel(new FakeDatabaseService())
            {
                TitleInput = "Invalid Entry",
                AmountInput = "not-a-number"
            };
            // Act
            vm.AddExpenseCommand.Execute(null);
            // Assert: Ensure invalid input is ignored cleanly
            Assert.AreEqual(0,vm.Expenses.Count);
            Assert.AreEqual(0m,vm.TotalSpent);
            Assert.AreEqual("None", vm.TopCategory);
        }
        [TestMethod]
        public void FilterAndDelete_UpdatesVisibleViewAndRecalculatesTotals()
        {
            // Arrange: Seed two expenses across different categories
            var fakeDb = new FakeDatabaseService();
            fakeDb.AddExpense(new ExpenseItem { Title = "Groceries", Amount = 40m, Category = "Food" });
            fakeDb.AddExpense(new ExpenseItem { Title = "Train Ticket", Amount = 15m, Category = "Transport" });
            var vm = new MainViewModel(fakeDb);
            // Act 1: Filter by category and search text
            vm.FilterCategory = "Food";
            vm.SearchQuery = "Groc";
            var visibleItems = vm.ExpensesView.Cast<ExpenseItem>().ToList();
            // Assert 1: Omly the matching item apeears in ExpensesView
            Assert.AreEqual(1, visibleItems.Count);
            Assert.AreEqual("Groceries", visibleItems[0].Title);
            // Act 2: Delete the item and verify totals update
            vm.DeleteExpenseCommand.Execute(visibleItems[0]);
            // Assert 2: Remaining item becomes the sole total and top category
            Assert.AreEqual(1,vm.Expenses.Count);
            Assert.AreEqual(15m, vm.TotalSpent);
            Assert.AreEqual("Transport", vm.TopCategory);
        }
    }
}

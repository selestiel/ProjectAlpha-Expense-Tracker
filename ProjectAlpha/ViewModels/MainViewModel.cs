using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using ProjectAlpha.Models;
using ProjectAlpha.Services;

namespace ProjectAlpha.ViewModels
{
   /// <summary>
    /// Manages UI state, user commands, in-memory filtering, and LINQ summary metrics
    /// for the main expense tracking window.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDatabaseService _db;
        // Input fields bound to the top entry bar 
        [ObservableProperty]
        private string _TitleInput = string.Empty;
        [ObservableProperty]
        private string _AmountInput = string.Empty;
        [ObservableProperty]
        private string _SelectedCategory = "Food";
        // Summary metrics recalculated whenever expenses are added or removed
        [ObservableProperty]
        private decimal _TotalSpent;
        [ObservableProperty]
        private string _TopCategory = "None";
        // Search & filter properties triggering immediate ICollectionView refreshes
        private string _SearchQuery = string.Empty;
        public string SearchQuery
        {
            get => _SearchQuery;
            set
            {
                if (SetProperty(ref _SearchQuery, value))
                    ExpensesView.Refresh();
            }
        }
        private string _FilterCategory = "All";
        public string FilterCategory
        {
            get => _FilterCategory;
            set
            {
                if (SetProperty(ref _FilterCategory, value))
                    ExpensesView.Refresh();
            }
        }
        public List<string> Categories { get; } = ["Food", "Transport", "Bills", "Entertainment", "General"];
        public List<string> FilterCategories { get; } = ["All", "Food", "Transport", "Bills", "Entertainment", "General"];
        public ObservableCollection<ExpenseItem> Expenses { get; } = [];
        /// <summary>
        /// CollectionView wrapper enabling instant in-memory filtering without DB queries.
        /// </summary>
        public ICollectionView ExpensesView { get; }
        // Parameterless constructor kept for XAML design-time preview support
        public MainViewModel() : this (new DatabaseService()) { }
        // Primary constructor used by App.xaml.cs (DI) and unit tests
        public MainViewModel(IDatabaseService db)
        {
            _db = db;
            ExpensesView = CollectionViewSource.GetDefaultView(Expenses);
            ExpensesView.Filter = FilterExpense;
            LoadExpenses();
        }
        /// <summary>
        /// Reloads all expenses from storage and updates LINQ-aggregated dashboard metrics.
        /// </summary>
        private void LoadExpenses()
        {
            Expenses.Clear();
            foreach (var item in _db.GetAllExpenses())
            {
                Expenses.Add(item);
            }
            TotalSpent = Expenses.Sum(x => x.Amount);
            TopCategory = Expenses
                .GroupBy(x => x.Category)
                .OrderByDescending(g => g.Sum(x => x.Amount))
                .Select(g => g.Key)
                .FirstOrDefault() ?? "None";
        }

        /// <summary>
        /// Predicate applied to each item in <see cref="ExpensesView"/> during filtering. 
        /// </summary>
        private bool FilterExpense(object obj)
        {
            if (obj is not ExpenseItem item) return false;
            bool matchesCategoty = FilterCategory == "All" || item.Category == FilterCategory;
            bool matchesSearch = string.IsNullOrWhiteSpace(SearchQuery) || item.Title.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase);
            return matchesCategoty && matchesSearch;
        }
        /// <summary>
        /// Validates user input(supporting both '.' and ',' decimals) and persists a new expense. 
        /// </summary>
        [RelayCommand]
        private void AddExpense()
        {
            var normalizedAmount = AmountInput?.Trim().Replace(',', '.');
            if (string.IsNullOrWhiteSpace(TitleInput) || 
                !decimal.TryParse(
                    normalizedAmount,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out decimal parsedAmount))
            {
                return;
            }
            var newItem = new ExpenseItem
            {
                Title = TitleInput.Trim(),
                Amount = parsedAmount,
                Category = SelectedCategory,
                Date = DateTime.Now
            };
            _db.AddExpense(newItem);
            LoadExpenses();
            // Reset input fields after successful save
            TitleInput = string.Empty;
            AmountInput = string.Empty;
        }
        /// <summary>
        /// Removes the selected expense from persistent storage and refreshes totals.
        /// </summary>
        [RelayCommand]
        private void DeleteExpense(ExpenseItem? item)
        {
            if (item is null) return;
            _db.DeleteExpense(item.Id);
            LoadExpenses();
        }
        /// <summary>
        /// Exports currently cisible(filtered) expenses to a UTF-8 CSV file with proper quote escaping.
        /// </summary>
        [RelayCommand]
        private void ExportToCsv()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"Expenses_{DateTime.Now:dd-MM-yyyy}.csv"
            };
            if (dialog.ShowDialog() != true) return;
            var sb = new StringBuilder();
            sb.AppendLine("Date,Title,Category,Amount");
            foreach (ExpenseItem item in ExpensesView)
            {
                // Wrap titles in quotes and double=escape internal quotes so commas don't break CSV columns
                string safeTitle = $"\"{item.Title.Replace("\"", "\"\"")}\"";
                string formattedAmount = item.Amount.ToString("0.00", CultureInfo.InvariantCulture);
                sb.AppendLine($"{item.Date:dd-MM-yyyy HH:mm:ss},{safeTitle},{item.Category},{formattedAmount}");
            }
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Expenses exported successfully!", "Export Complete");
        } 
    }
}

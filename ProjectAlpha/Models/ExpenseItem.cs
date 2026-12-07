

namespace ProjectAlpha.Models
{
    /// <summary>
    /// Represents a single expense transaction stored in SQLite and displayed in the UI
    /// </summary>
    public class ExpenseItem
    {
        public int Id { get; set; }
        public string Title {  get; set; }= string.Empty;
        public decimal Amount {  get; set; }
        public string Category { get; set; } = "General";
        public DateTime Date {  get; set; } = DateTime.Now;

    }
}

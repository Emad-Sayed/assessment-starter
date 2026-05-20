using System.ComponentModel.DataAnnotations;

namespace Domain.Expenses
{
    public class Expense
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "AED";
        public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;
        public string SubmittedBy { get; set; } = string.Empty;
        public string? ApprovedBy { get; set; }
        public string? ExternalReference { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }

    public enum ExpenseStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
}

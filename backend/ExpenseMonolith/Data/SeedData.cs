using ExpenseMonolith.Models;

namespace ExpenseMonolith.Data;

public static class SeedData
{
    public static void EnsureSeeded(AppDbContext db)
    {
        if (db.Expenses.Any()) return;

        db.Expenses.AddRange(
            new Expense { Title = "Taxi", Amount = 45.50m, Currency = "AED", Status = ExpenseStatus.Pending, SubmittedBy = "employee1" },
            new Expense { Title = "Hotel", Amount = 620.00m, Currency = "AED", Status = ExpenseStatus.Pending, SubmittedBy = "employee1" },
            new Expense { Title = "Laptop Adapter", Amount = 150.00m, Currency = "AED", Status = ExpenseStatus.Approved, SubmittedBy = "employee2", ApprovedBy = "manager1" }
        );

        db.SaveChanges();
    }
}

using ExpenseMonolith.Models;

namespace ExpenseMonolith.Data;

public static class SeedData
{
    public static void EnsureSeeded(AppDbContext db)
    {
        if (db.Expenses.Any()) return;

        db.Expenses.AddRange(
            new Expense {Key = "1", Title = "Taxi", Amount = 45.50m, Currency = "AED", Status = ExpenseStatus.Pending, SubmittedBy = "employee1" },
            new Expense {Key = "2", Title = "Hotel", Amount = 620.00m, Currency = "AED", Status = ExpenseStatus.Pending, SubmittedBy = "employee1" },
            new Expense {Key = "3", Title = "Laptop Adapter", Amount = 150.00m, Currency = "AED", Status = ExpenseStatus.Approved, SubmittedBy = "employee2", ApprovedBy = "manager1" }
        );

        db.SaveChanges();
    }
}

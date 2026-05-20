using Domain.Expenses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Expenses
{
    public class ExpensesRepository : IExpenseRepository
    {
        private AppDbContext _context { get; set; }

        public ExpensesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Expense> ApproveAsync(int id, string manager)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(
                e => e.Id == id
            );
            if (expense is null) throw new Exception("Expense not found");

            expense.Status = ExpenseStatus.Approved;
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<Expense> RejectAsync(int id, string manager)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(
                    e => e.Id == id
                );
            if (expense is null) throw new Exception("Expense not found");

            expense.Status = ExpenseStatus.Rejected;

            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<Expense> GetByIdAsync(int id)
        {
            var allExpenses = await _context.Expenses.ToListAsync();
            var expense = await _context.Expenses.FirstOrDefaultAsync(
                e => e.Id == id
            );
            if (expense is null) throw new Exception("Expense not found");
            return expense;
        }
    }
}

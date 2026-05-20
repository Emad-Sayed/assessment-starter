
namespace Domain.Expenses
{
    public interface IExpenseRepository
    {
        Task<Expense> GetByIdAsync(int id);
        Task<Expense> ApproveAsync(int id, string manager);
        Task<Expense> RejectAsync(int id, string manager);

    }
}

using MediatR;

namespace Application.Expenses.Approve
{
    public record ApproveExpenseCommand(int Id, string Manager) : IRequest<bool>;

}

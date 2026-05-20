using MediatR;

namespace Application.Expenses.Reject
{
    public record RejectExpenseCommand(int Id, string Manager) : IRequest<bool>;

}

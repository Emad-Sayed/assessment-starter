using Domain.Expenses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Expenses.Reject
{
    public class RejectCommandHandler : IRequestHandler<RejectExpenseCommand, bool>
    {
        private readonly IExpenseRepository _repository;

        public RejectCommandHandler(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(RejectExpenseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var expense = await _repository.GetByIdAsync(request.Id);
                if (expense.Status != ExpenseStatus.Pending)
                    return false;

                var result = await _repository.RejectAsync(request.Id, request.Manager);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}

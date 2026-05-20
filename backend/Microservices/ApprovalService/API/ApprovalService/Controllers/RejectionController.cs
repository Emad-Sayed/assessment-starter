using Application.Expenses.Approve;
using Application.Expenses.Reject;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ApprovalService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RejectionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RejectionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Reject([FromRoute] int id, [FromQuery] string manager = "manager1")
        {
            var command = new RejectExpenseCommand(id, manager);
            var result = await _mediator.Send(command);
            return Ok(new { success = result });
        }
    }
}


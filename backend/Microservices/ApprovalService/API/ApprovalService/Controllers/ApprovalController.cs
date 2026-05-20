using Application.Expenses.Approve;
using Domain.Expenses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApprovalService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApprovalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Approve([FromRoute] int id, [FromQuery] string manager = "manager1")
        {
            var command = new ApproveExpenseCommand(id, manager);
            var result = await _mediator.Send(command);
            return Ok(new { success = result });
        }
    }
}

using ExpenseMonolith.Data;
using ExpenseMonolith.Dtos;
using ExpenseMonolith.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseMonolith.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ExpensesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponse>>> Get([FromQuery] ExpenseStatus? status = null)
    {
        var q = _db.Expenses.AsNoTracking().OrderByDescending(x => x.CreatedAt).AsQueryable();
        if (status is not null) q = q.Where(x => x.Status == status);

        var data = await q.Take(200).Select(x => new ExpenseResponse(
            x.Id, x.Title, x.Amount, x.Currency, x.Status, x.SubmittedBy, x.ApprovedBy, x.CreatedAt
        )).ToListAsync();

        return Ok(data);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Submit([FromBody] SubmitExpenseRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title)) return BadRequest("Title is required");
        if (req.Amount <= 0) return BadRequest("Amount must be > 0");

        //get key from header idempotency-key 
        var key = Request.Headers["idempotency-key"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(key))
        {
            return BadRequest("Idempotency key is required");
        }


        var existingExpense = await _db.Expenses.FirstOrDefaultAsync(e => e.Key == key);
        if (existingExpense is not null) return Conflict(new { message = "Expense with the same key already exists" });

        var expense = new Expense
        {
            Key = key,
            Title = req.Title.Trim(),
            Amount = req.Amount,
            Currency = string.IsNullOrWhiteSpace(req.Currency) ? "AED" : req.Currency.Trim().ToUpperInvariant(),
            SubmittedBy = req.SubmittedBy.Trim(),
            Status = ExpenseStatus.Pending,
        };

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        var res = new ExpenseResponse(expense.Id, expense.Title, expense.Amount, expense.Currency, expense.Status, expense.SubmittedBy, expense.ApprovedBy, expense.CreatedAt);
        return CreatedAtAction(nameof(GetById), new { id = expense.Id }, res);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseResponse>> GetById([FromRoute] int id)
    {
        var x = await _db.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (x is null) return NotFound();
        return Ok(new ExpenseResponse(x.Id, x.Title, x.Amount, x.Currency, x.Status, x.SubmittedBy, x.ApprovedBy, x.CreatedAt));
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve([FromRoute] int id, [FromQuery] string manager = "manager1")
    {
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null) return NotFound();

        if (expense.Status != ExpenseStatus.Pending)
            return Conflict(new { message = "Already processed" });

        await Task.Delay(80);

        expense.Status = ExpenseStatus.Approved;
        expense.ApprovedBy = manager;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch(DbUpdateConcurrencyException ex)
        {
            throw new Exception("Concurrency conflict occurred. The expense might have been processed by another manager.", ex);
        }

        return Ok(new { id = expense.Id, status = expense.Status.ToString(), approvedBy = expense.ApprovedBy });
    }

    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject([FromRoute] int id, [FromQuery] string manager = "manager1")
    {
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null) return NotFound();

        if (expense.Status != ExpenseStatus.Pending)
            return Conflict(new { message = "Already processed" });

        await Task.Delay(80);

        expense.Status = ExpenseStatus.Rejected;
        expense.ApprovedBy = manager;
        await _db.SaveChangesAsync();

        return Ok(new { id = expense.Id, status = expense.Status.ToString(), approvedBy = expense.ApprovedBy });
    }
}

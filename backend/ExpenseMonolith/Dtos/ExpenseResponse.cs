using ExpenseMonolith.Models;

namespace ExpenseMonolith.Dtos;

public record ExpenseResponse(
    int Id,
    string Title,
    decimal Amount,
    string Currency,
    ExpenseStatus Status,
    string SubmittedBy,
    string? ApprovedBy,
    DateTimeOffset CreatedAt
);

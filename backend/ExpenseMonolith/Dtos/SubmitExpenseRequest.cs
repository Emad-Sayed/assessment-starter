namespace ExpenseMonolith.Dtos;

public record SubmitExpenseRequest(
    string Title,
    decimal Amount,
    string Currency,
    string SubmittedBy
);

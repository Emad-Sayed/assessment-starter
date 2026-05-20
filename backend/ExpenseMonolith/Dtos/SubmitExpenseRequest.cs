namespace ExpenseMonolith.Dtos;

public record SubmitExpenseRequest(
    string Key,
    string Title,
    decimal Amount,
    string Currency,
    string SubmittedBy
);

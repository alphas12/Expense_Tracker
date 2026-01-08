namespace Expense_Tracker.api.DTOs;

public record ExpenseDetailsDTO(
    int ExpensesId,
    string ExpenseName,
    decimal ExpenseAmount,
    DateOnly ExpenseDate,
    int CategoryId,
    string? ExpenseDescription
);

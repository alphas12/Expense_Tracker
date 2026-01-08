namespace Expense_Tracker.api.DTOs;

public record IncomeDTO
(
    int IncomeId,
    string Source,
    decimal Amount,
    DateOnly IncomeDate
);

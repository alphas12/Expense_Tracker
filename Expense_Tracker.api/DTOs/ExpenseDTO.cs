using System.ComponentModel;

namespace Expense_Tracker.api.DTOs;

public record ExpenseDTO(
    int ExpensesId,
    string ExpenseName,
    decimal ExpenseAmount,
    DateOnly ExpenseDate,
    string CategoryName
);
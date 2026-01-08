using System;

namespace Expense_Tracker.api.Model;

public class Expense {
    public int ExpenseId { get; set; }
    public required string ExpenseName { get; set; }
    public required decimal ExpenseAmount { get; set; }
    public required DateOnly ExpenseDate { get; set; }
    public string? ExpenseDescription { get; set; }

    // Foreign Key
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

using System;

namespace Expense_Tracker.api.Model;

public class Income
{
    public int IncomeId { get; set; }
    public required string Source { get; set; }
    public required decimal Amount { get; set; }
    public required DateOnly IncomeDate { get; set; }
}

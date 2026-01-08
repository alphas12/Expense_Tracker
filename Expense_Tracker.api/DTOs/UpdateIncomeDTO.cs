using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker.api.DTOs;

public record UpdateIncomeDTO(
    [Required][StringLength(100)] string Source,
    [Required] decimal Amount,
    [Required] DateOnly IncomeDate
);

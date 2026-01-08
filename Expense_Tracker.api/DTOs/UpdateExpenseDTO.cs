using System.ComponentModel.DataAnnotations;
namespace Expense_Tracker.api.DTOs;


public record UpdateExpenseDTO(
    [Required][StringLength(100)] string ExpenseName,
    [Required] decimal ExpenseAmount,
    [Required] DateOnly ExpenseDate,
    [Range(1,50)] int CategoryId,
    string? ExpenseDescription
);
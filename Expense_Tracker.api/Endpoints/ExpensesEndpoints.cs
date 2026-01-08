
using Expense_Tracker.api.Data;
using Expense_Tracker.api.DTOs;
using Expense_Tracker.api.Model;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker.api.Endpoints;

public static class ExpensesEndpoints{
    
    const String GetExpensesEndpointName = "GetExpenses";

    public static void MapExpensesEndpoints (this WebApplication app)
    {   
        var group = app.MapGroup("/expense");

        group.MapGet("/", async (ExpenseStoreContext dbContext) =>
              await dbContext.Expenses
                .Include (expense => expense.Category)
                .Select (expense => new ExpenseDTO(
                    expense.ExpenseId, 
                    expense.ExpenseName,
                    expense.ExpenseAmount,
                    expense.ExpenseDate,
                    expense.Category!.CategoryName
                ))
                .AsNoTracking()
                .ToListAsync());
    

        group.MapGet("/{id}", async (int id, ExpenseStoreContext dbContext) =>
        {
            var expense = await dbContext.Expenses.FindAsync(id);

            return expense is null ? Results.NotFound() : 
                Results.Ok(new ExpenseDetailsDTO(
                    expense.ExpenseId,
                    expense.ExpenseName,
                    expense.ExpenseAmount,
                    expense.ExpenseDate,
                    expense.CategoryId,
                    expense.ExpenseDescription
                ));
        })
        .WithName(GetExpensesEndpointName);
        
        group.MapPost("/", async (AddExpenseDTO newExpense, ExpenseStoreContext dbContext) =>
        {
            Expense expenses = new()
            {
                ExpenseName = newExpense.ExpenseName,
                ExpenseAmount = newExpense.ExpenseAmount,
                ExpenseDate = newExpense.ExpenseDate,
                CategoryId = newExpense.CategoryId,
                ExpenseDescription = newExpense.ExpenseDescription
            };
            
            dbContext.Expenses.Add(expenses);
            await dbContext.SaveChangesAsync();

            ExpenseDetailsDTO expenseDetails = new(
                expenses.ExpenseId,
                expenses.ExpenseName,
                expenses.ExpenseAmount,
                expenses.ExpenseDate,
                expenses.CategoryId,
                expenses.ExpenseDescription
            );

        

            return Results.CreatedAtRoute(GetExpensesEndpointName, new { id = expenses.ExpenseId }, expenseDetails);
            
        });

        group.MapPut("/{id}", async (int id, UpdateExpenseDTO updatedExpense, ExpenseStoreContext dbContext) =>
        {
            var existingExpense = await dbContext.Expenses.FindAsync(id);


            if (existingExpense is null){
                return Results.NotFound();
            } else{
                existingExpense.ExpenseName = updatedExpense.ExpenseName;
                existingExpense.ExpenseAmount = updatedExpense.ExpenseAmount;
                existingExpense.ExpenseDate = updatedExpense.ExpenseDate;
                existingExpense.CategoryId = updatedExpense.CategoryId;
                existingExpense.ExpenseDescription = updatedExpense.ExpenseDescription;
            }
        
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (int id, ExpenseStoreContext dbContext) =>
        {
            await dbContext.Expenses.Where(expense => expense.ExpenseId == id).ExecuteDeleteAsync();
            return Results.NoContent();
        });
    }
    
}

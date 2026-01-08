using Expense_Tracker.api.Data;
using Expense_Tracker.api.DTOs;
using Expense_Tracker.api.Model;
using Microsoft.EntityFrameworkCore;
public static class IncomeEndpoints
{
   const String GetIncomesEndpointName = "GetIncomes";


   public static void MapIncomeEndpoints(this WebApplication app){

    var group = app.MapGroup("/income");

    group.MapGet("/", async (ExpenseStoreContext dbContext) =>
          await dbContext.Incomes
            .Select (income => new IncomeDTO(
                income.IncomeId, 
                income.Source,
                income.Amount,
                income.IncomeDate
            ))
            .AsNoTracking()
            .ToListAsync());

    group.MapGet("/{id}", async (int id, ExpenseStoreContext dbContext) =>
    {
        var income = await dbContext.Incomes.FindAsync(id);
        return income is null ? Results.NotFound() : 
            Results.Ok(new IncomeDTO(
                income.IncomeId,
                income.Source,
                income.Amount,
                income.IncomeDate
            ));
    }).WithName(GetIncomesEndpointName);

    group.MapPost("/", async (AddIncomeDTO newIncome, ExpenseStoreContext dbContext) =>
    {
        Income income = new()
        {
            Source = newIncome.Source,
            Amount = newIncome.Amount,
            IncomeDate = newIncome.IncomeDate
        };
        
        dbContext.Incomes.Add(income);
        await dbContext.SaveChangesAsync();

        return Results.CreatedAtRoute(GetIncomesEndpointName, 
            new { id = income.IncomeId }, 
            new IncomeDTO(
                income.IncomeId,
                income.Source,
                income.Amount,
                income.IncomeDate
            ));
    });

    group.MapPut("/{id}", async (int id, UpdateIncomeDTO updatedIncome, ExpenseStoreContext dbContext) =>
    {
        var income =  await dbContext.Incomes.FindAsync(id);

        if (income is null)
        {
            return Results.NotFound();
        }

        income.Source = updatedIncome.Source;
        income.Amount = updatedIncome.Amount;
        income.IncomeDate = updatedIncome.IncomeDate;

        await dbContext.SaveChangesAsync();

        return Results.NoContent();
    });

    group.MapDelete("/{id}", async (int id, ExpenseStoreContext dbContext) =>
    {
       await dbContext.Incomes
            .Where(income => income.IncomeId == id)
            .ExecuteDeleteAsync();

        return Results.NoContent();
    });
    
   }
}
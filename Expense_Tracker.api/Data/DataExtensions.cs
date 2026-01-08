

using Expense_Tracker.api.DTOs;
using Expense_Tracker.api.Model;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker.api.Data;

public static class DataExtensions
{
    public static void MigrateDb (this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ExpenseStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddExpenseStoreDB(this WebApplicationBuilder builder)
    {
        var connString  = builder.Configuration.GetConnectionString("ExpenseStore");
        builder.Services.AddScoped<ExpenseStoreContext>();
        builder.Services.AddSqlite<ExpenseStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if(!context.Set<Category>().Any())
                {
                    context.Set<Category>().AddRange(
                        new Category { CategoryName = "Food & Drinks" },
                        new Category { CategoryName = "Grocery" },
                        new Category { CategoryName = "Shopping" },
                        new Category { CategoryName = "Rent" },
                        new Category { CategoryName = "Transportation" },
                        new Category { CategoryName = "Utilities" },
                        new Category { CategoryName = "Entertainment" },
                        new Category { CategoryName = "Healthcare" }
                    );
                    context.SaveChanges();
                }

            })
            
        );
    }
}

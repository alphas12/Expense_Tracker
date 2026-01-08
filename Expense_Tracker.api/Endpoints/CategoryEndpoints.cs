
using Expense_Tracker.api.Data;
using Expense_Tracker.api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker.api.Endpoints;

public static class CategoryEndpoints
{

    const String GetCategoriesEndpointName = "GetCategories";

    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/category");

        group.MapGet("/", async (ExpenseStoreContext dbContext) =>
              await dbContext.Categories
                .Select(category => new CategoryDto(
                    category.CategoryId,
                    category.CategoryName
                ))
                .AsNoTracking()
                .ToListAsync()
        );
    }

}

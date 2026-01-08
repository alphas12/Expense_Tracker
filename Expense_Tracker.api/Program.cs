
using Expense_Tracker.api.Data;
using Expense_Tracker.api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddExpenseStoreDB();

var app = builder.Build();

app.MigrateDb();
app.MapExpensesEndpoints();
app.MapCategoryEndpoints();
app.MapIncomeEndpoints();

app.Run();
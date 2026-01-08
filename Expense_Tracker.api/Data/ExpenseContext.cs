

using Expense_Tracker.api.Model;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker.api.Data;
public class ExpenseStoreContext (DbContextOptions<ExpenseStoreContext> options) : DbContext(options)
{

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Income> Incomes => Set<Income>();
}

using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Entities;
using PFT.Models.Enums;
using PFT.Models.ViewModels;

namespace PFT.Services;

public class BudgetService(AppDbContext db) : IBudgetService
{
    public async Task<IEnumerable<Budget>> GetAllAsync(string userId, int month, int year)
        => await db.Budgets
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .OrderBy(b => b.Category.Name)
            .ToListAsync();

    public async Task<IEnumerable<BudgetProgressViewModel>> GetProgressAsync(string userId, int month, int year)
    {
        var budgets = await GetAllAsync(userId, month, year);
        if (!budgets.Any()) return Enumerable.Empty<BudgetProgressViewModel>();

        var categoryIds = budgets.Select(b => b.CategoryId).ToList();

        // Single query: sum expenses per category for the given month/year
        var spentByCategory = await db.Transactions
            .Where(t => t.UserId == userId
                     && t.CategoryId != null
                     && categoryIds.Contains(t.CategoryId!.Value)
                     && t.Type == TransactionType.Expense
                     && t.Date.Month == month
                     && t.Date.Year == year)
            .GroupBy(t => t.CategoryId!.Value)
            .Select(g => new { CategoryId = g.Key, Total = g.Sum(t => t.Amount) })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Total);

        return budgets.Select(budget => new BudgetProgressViewModel
        {
            Budget = budget,
            Spent  = spentByCategory.GetValueOrDefault(budget.CategoryId, 0m)
        });
    }

    public async Task<Budget> GetByIdAsync(int id, string userId)
        => await db.Budgets
               .Include(b => b.Category)
               .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId)
           ?? throw new InvalidOperationException("Бюджетът не е намерен.");

    public async Task CreateAsync(string userId, BudgetFormViewModel form)
    {
        bool exists = await db.Budgets.AnyAsync(b =>
            b.UserId == userId &&
            b.CategoryId == form.CategoryId &&
            b.Month == form.Month &&
            b.Year == form.Year);

        if (exists)
            throw new InvalidOperationException(
                "Вече съществува бюджет за тази категория и месец.");

        db.Budgets.Add(new Budget
        {
            UserId = userId,
            CategoryId = form.CategoryId,
            MonthlyLimit = form.MonthlyLimit,
            Month = form.Month,
            Year = form.Year
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, string userId, BudgetFormViewModel form)
    {
        var budget = await GetByIdAsync(id, userId);
        budget.MonthlyLimit = form.MonthlyLimit;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var budget = await GetByIdAsync(id, userId);
        db.Budgets.Remove(budget);
        await db.SaveChangesAsync();
    }
}

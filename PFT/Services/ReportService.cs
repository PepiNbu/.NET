using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Enums;

namespace PFT.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MonthlySummaryData> GetMonthlySummaryAsync(string userId, int months)
    {
        // Build the ordered list of months to cover (oldest first)
        var periods = Enumerable.Range(0, months)
            .Select(i => DateTime.Today.AddMonths(-(months - 1 - i)))
            .Select(d => (d.Year, d.Month))
            .ToList();

        var labels  = new List<string>();
        var income  = new List<decimal>();
        var expenses = new List<decimal>();

        var bg = new CultureInfo("bg-BG");

        foreach (var (year, month) in periods)
        {
            labels.Add(new DateTime(year, month, 1).ToString("MMM yyyy", bg));

            income.Add(await _db.Transactions
                .Where(t => t.UserId == userId
                         && t.Type == TransactionType.Income
                         && t.Date.Year == year
                         && t.Date.Month == month)
                .SumAsync(t => (decimal?)t.Amount) ?? 0);

            expenses.Add(await _db.Transactions
                .Where(t => t.UserId == userId
                         && t.Type == TransactionType.Expense
                         && t.Date.Year == year
                         && t.Date.Month == month)
                .SumAsync(t => (decimal?)t.Amount) ?? 0);
        }

        return new MonthlySummaryData(labels, income, expenses);
    }

    public async Task<CategoryBreakdownData> GetCategoryBreakdownAsync(string userId, int month, int year)
    {
        var rows = await _db.Transactions
            .Where(t => t.UserId == userId
                     && t.Type == TransactionType.Expense
                     && t.Date.Month == month
                     && t.Date.Year == year
                     && t.Category != null
                     && t.Category.Name != "Превод")
            .GroupBy(t => t.Category!.Name)
            .Select(g => new { Name = g.Key, Total = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return new CategoryBreakdownData(
            rows.Select(r => r.Name).ToList(),
            rows.Select(r => r.Total).ToList()
        );
    }
}

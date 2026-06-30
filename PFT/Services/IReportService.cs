namespace PFT.Services;

public interface IReportService
{
    /// <summary>
    /// Returns income and expense totals for the last <paramref name="months"/> months.
    /// Used by both the line trend chart and the bar chart.
    /// </summary>
    Task<MonthlySummaryData> GetMonthlySummaryAsync(string userId, int months);

    /// <summary>
    /// Returns expense amounts grouped by category for the given month/year.
    /// Used by the pie chart.
    /// </summary>
    Task<CategoryBreakdownData> GetCategoryBreakdownAsync(string userId, int month, int year);
}

public record MonthlySummaryData(
    List<string> Labels,
    List<decimal> Income,
    List<decimal> Expenses
);

public record CategoryBreakdownData(
    List<string> Labels,
    List<decimal> Amounts
);

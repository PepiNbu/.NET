using PFT.Models.Entities;

namespace PFT.Models.ViewModels;

public class DashboardViewModel
{
    // Fix 5: one card per currency — no cross-currency sum
    public Dictionary<string, decimal> BalanceByCurrency { get; set; } = new();

    public decimal MonthlyIncome { get; set; }
    public decimal MonthlyExpenses { get; set; }

    public IEnumerable<Transaction> RecentTransactions { get; set; } = new List<Transaction>();
    public IEnumerable<BudgetProgressViewModel> BudgetSummaries { get; set; } = new List<BudgetProgressViewModel>();

    public int CurrentMonth { get; set; } = DateTime.Today.Month;
    public int CurrentYear { get; set; } = DateTime.Today.Year;
}

using PFT.Models.Entities;

namespace PFT.Models.ViewModels;

public class BudgetProgressViewModel
{
    public Budget Budget { get; set; } = null!;
    public decimal Spent { get; set; }

    public decimal ProgressPercent => Budget.MonthlyLimit > 0 ? Math.Min(Spent / Budget.MonthlyLimit * 100, 100) : 0;

    public decimal Remaining => Math.Max(Budget.MonthlyLimit - Spent, 0);

    // Bootstrap color class: green < 80%, yellow >= 80%, red >= 100%
    public string StatusClass => ProgressPercent >= 100 ? "danger" : ProgressPercent >= 80  ? "warning" : "success";
}

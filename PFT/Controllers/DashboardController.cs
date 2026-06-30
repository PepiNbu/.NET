using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFT.Models.Entities;
using PFT.Models.Enums;
using PFT.Models.ViewModels;
using PFT.Services;

namespace PFT.Controllers;

[Authorize]
public class DashboardController(
    IAccountService accountService,
    ITransactionService transactionService,
    IBudgetService budgetService,
    UserManager<ApplicationUser> userManager)
    : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var now = DateTime.Today;

        var accounts = await accountService.GetAllAsync(userId);

        var vm = new DashboardViewModel
        {
            BalanceByCurrency = accounts
                .GroupBy(a => a.Currency)
                .ToDictionary(g => g.Key, g => g.Sum(a => a.Balance)),

            MonthlyIncome = await transactionService
                .GetMonthlyTotalAsync(userId, TransactionType.Income, now.Month, now.Year),

            MonthlyExpenses = await transactionService
                .GetMonthlyTotalAsync(userId, TransactionType.Expense, now.Month, now.Year),

            RecentTransactions = await transactionService.GetRecentAsync(userId, 5),

            BudgetSummaries = await budgetService.GetProgressAsync(userId, now.Month, now.Year),

            CurrentMonth = now.Month,
            CurrentYear = now.Year
        };

        return View(vm);
    }
}

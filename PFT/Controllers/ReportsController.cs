using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFT.Models.Entities;
using PFT.Services;

namespace PFT.Controllers;

[Authorize]
public class ReportsController(IReportService reportService, UserManager<ApplicationUser> userManager)
    : Controller
{
    public IActionResult Index()
    {
        ViewBag.CurrentMonth = DateTime.Today.Month;
        ViewBag.CurrentYear  = DateTime.Today.Year;
        return View();
    }

    // ── JSON endpoints consumed by Chart.js ───────────────────────────────────

    /// <summary>
    /// Income and expense totals for the last N months.
    /// Powers the line (trend) chart and the bar (comparison) chart.
    /// </summary>
    [HttpGet]
    public async Task<JsonResult> MonthlySummary(int months = 6)
    {
        var userId = userManager.GetUserId(User)!;
        var data   = await reportService.GetMonthlySummaryAsync(userId, Math.Clamp(months, 1, 24));
        return Json(new { data.Labels, data.Income, data.Expenses });
    }

    /// <summary>
    /// Expense totals grouped by category for the given month/year.
    /// Powers the pie (breakdown) chart.
    /// </summary>
    [HttpGet]
    public async Task<JsonResult> ByCategory(int month, int year)
    {
        var userId = userManager.GetUserId(User)!;
        var data   = await reportService.GetCategoryBreakdownAsync(userId, month, year);
        return Json(new { data.Labels, data.Amounts });
    }
}

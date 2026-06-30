using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PFT.Models.Entities;
using PFT.Models.Enums;
using PFT.Models.ViewModels;
using PFT.Services;

namespace PFT.Controllers;

[Authorize]
public class BudgetsController(IBudgetService budgetService, ICategoryService categoryService, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index(int? month, int? year)
    {
        var userId = userManager.GetUserId(User)!;
        var m = month ?? DateTime.Today.Month;
        var y = year  ?? DateTime.Today.Year;

        var progress = await budgetService.GetProgressAsync(userId, m, y);

        ViewBag.Month = m;
        ViewBag.Year  = y;
        ViewBag.MonthName = new DateTime(y, m, 1).ToString("MMMM yyyy");

        // Navigation: prev / next month
        var prev = new DateTime(y, m, 1).AddMonths(-1);
        var next = new DateTime(y, m, 1).AddMonths(1);
        ViewBag.PrevMonth = prev.Month;
        ViewBag.PrevYear  = prev.Year;
        ViewBag.NextMonth = next.Month;
        ViewBag.NextYear  = next.Year;

        return View(progress);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = userManager.GetUserId(User)!;
        await PopulateCategoryListAsync(userId);
        return View(new BudgetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BudgetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var userId = userManager.GetUserId(User)!;
            await PopulateCategoryListAsync(userId);
            return View(model);
        }

        try
        {
            var userId = userManager.GetUserId(User)!;
            await budgetService.CreateAsync(userId, model);
            TempData["Success"] = "Бюджетът е създаден успешно.";
            return RedirectToAction(nameof(Index), new { month = model.Month, year = model.Year });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var userId = userManager.GetUserId(User)!;
            await PopulateCategoryListAsync(userId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = userManager.GetUserId(User)!;
        try
        {
            var budget = await budgetService.GetByIdAsync(id, userId);
            var model = new BudgetFormViewModel
            {
                CategoryId   = budget.CategoryId,
                MonthlyLimit = budget.MonthlyLimit,
                Month        = budget.Month,
                Year         = budget.Year
            };
            PopulateEditViewBag(id, budget);
            return View(model);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BudgetFormViewModel model)
    {
        var userId = userManager.GetUserId(User)!;

        if (!ModelState.IsValid)
        {
            var budget = await budgetService.GetByIdAsync(id, userId);
            PopulateEditViewBag(id, budget);
            return View(model);
        }

        try
        {
            await budgetService.UpdateAsync(id, userId, model);
            TempData["Success"] = "Бюджетът е обновен успешно.";
            return RedirectToAction(nameof(Index), new { month = model.Month, year = model.Year });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var budget = await budgetService.GetByIdAsync(id, userId);
            PopulateEditViewBag(id, budget);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = userManager.GetUserId(User)!;
        try
        {
            var budget = await budgetService.GetByIdAsync(id, userId);
            int month = budget.Month, year = budget.Year;
            await budgetService.DeleteAsync(id, userId);
            TempData["Success"] = "Бюджетът е изтрит успешно.";
            return RedirectToAction(nameof(Index), new { month, year });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private async Task PopulateCategoryListAsync(string userId)
    {
        var categories = await categoryService.GetAvailableAsync(userId);
        var expenseCategories = categories
            .Where(c => c.Type == CategoryType.Expense && c.Name != "Превод")
            .OrderBy(c => c.Name);
        ViewBag.Categories = new SelectList(expenseCategories, "Id", "Name");
    }

    private void PopulateEditViewBag(int budgetId, Budget budget)
    {
        ViewBag.BudgetId = budgetId;
        ViewBag.CategoryName = $"{budget.Category.Icon} {budget.Category.Name}";
        ViewBag.MonthYearDisplay = new DateTime(budget.Year, budget.Month, 1)
            .ToString("MMMM yyyy", new System.Globalization.CultureInfo("bg-BG"));
    }
}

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
public class TransactionsController(
    ITransactionService transactionService,
    IAccountService accountService,
    ICategoryService categoryService,
    UserManager<ApplicationUser> userManager)
    : Controller
{
    public async Task<IActionResult> Index(TransactionFilterViewModel filter)
    {
        var userId = userManager.GetUserId(User)!;
        var result = await transactionService.GetFilteredAsync(userId, filter);
        await PopulateSelectListsAsync(userId);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = userManager.GetUserId(User)!;
        await PopulateSelectListsAsync(userId);
        return View(new TransactionFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var userId = userManager.GetUserId(User)!;
            await PopulateSelectListsAsync(userId);
            return View(model);
        }

        try
        {
            var userId = userManager.GetUserId(User)!;
            await transactionService.CreateAsync(userId, model);
            TempData["Success"] = "Транзакцията е добавена успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var userId = userManager.GetUserId(User)!;
            await PopulateSelectListsAsync(userId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = userManager.GetUserId(User)!;
        try
        {
            var tx = await transactionService.GetByIdAsync(id, userId);
            var form = new TransactionFormViewModel
            {
                AccountId   = tx.AccountId,
                ToAccountId = tx.ToAccountId,
                CategoryId  = tx.CategoryId,
                Amount      = tx.Amount,
                Type        = tx.Type,
                Note        = tx.Note,
                Date        = tx.Date
            };
            await PopulateSelectListsAsync(userId);
            return View(form);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TransactionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var userId = userManager.GetUserId(User)!;
            await PopulateSelectListsAsync(userId);
            return View(model);
        }

        try
        {
            var userId = userManager.GetUserId(User)!;
            await transactionService.UpdateAsync(id, userId, model);
            TempData["Success"] = "Транзакцията е обновена успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var userId = userManager.GetUserId(User)!;
            await PopulateSelectListsAsync(userId);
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
            await transactionService.DeleteAsync(id, userId);
            TempData["Success"] = "Транзакцията е изтрита успешно.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task PopulateSelectListsAsync(string userId)
    {
        var accounts = await accountService.GetAllAsync(userId);
        var categories = await categoryService.GetAvailableAsync(userId);

        ViewBag.Accounts = new SelectList(accounts, "Id", "Name");
        ViewBag.Categories = new SelectList(
            categories.Where(c => c.Name != "Превод"),
            "Id", "Name");
        ViewBag.TransactionTypes = new SelectList(
            Enum.GetValues<TransactionType>().Select(t => new { Value = (int)t, Text = t switch
            {
                TransactionType.Income   => "Приход",
                TransactionType.Expense  => "Разход",
                TransactionType.Transfer => "Превод",
                _                        => t.ToString()
            }}),
            "Value", "Text");
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFT.Models.Entities;
using PFT.Models.ViewModels;
using PFT.Services;

namespace PFT.Controllers;

[Authorize]
public class AccountsController(IAccountService accountService, UserManager<ApplicationUser> userManager)
    : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var accounts = await accountService.GetAllAsync(userId);
        return View(accounts);
    }

    [HttpGet]
    public IActionResult Create() => View(new AccountFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            var userId = userManager.GetUserId(User)!;
            await accountService.CreateAsync(userId, model);
            TempData["Success"] = "Сметката е създадена успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = userManager.GetUserId(User)!;
        try
        {
            var account = await accountService.GetByIdAsync(id, userId);
            var model = new AccountFormViewModel
            {
                Name = account.Name,
                Type = account.Type,
                Currency = account.Currency,
                InitialBalance = account.Balance
            };
            ViewBag.AccountId = id;
            ViewBag.CurrentBalance = account.Balance;
            return View(model);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AccountFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.AccountId = id;
            return View(model);
        }

        try
        {
            var userId = userManager.GetUserId(User)!;
            await accountService.UpdateAsync(id, userId, model);
            TempData["Success"] = "Сметката е обновена успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.AccountId = id;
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
            await accountService.DeleteAsync(id, userId);
            TempData["Success"] = "Сметката е изтрита успешно.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}

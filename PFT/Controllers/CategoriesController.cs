using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFT.Models.Entities;
using PFT.Models.ViewModels;
using PFT.Services;

namespace PFT.Controllers;

[Authorize]
public class CategoriesController(ICategoryService categoryService, UserManager<ApplicationUser> userManager)
    : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var categories = await categoryService.GetAvailableAsync(userId);
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            var userId = userManager.GetUserId(User)!;
            await categoryService.CreateAsync(userId, model);
            TempData["Success"] = "Категорията е създадена успешно.";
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
            var category = await categoryService.GetByIdAsync(id, userId);
            if (category.IsDefault)
            {
                TempData["Error"] = "Системните категории не могат да се редактират.";
                return RedirectToAction(nameof(Index));
            }
            var model = new CategoryFormViewModel
            {
                Name = category.Name,
                Icon = category.Icon,
                Type = category.Type
            };
            ViewBag.CategoryId = id;
            return View(model);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = id;
            return View(model);
        }

        try
        {
            var userId = userManager.GetUserId(User)!;
            await categoryService.UpdateAsync(id, userId, model);
            TempData["Success"] = "Категорията е обновена успешно.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.CategoryId = id;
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
            await categoryService.DeleteAsync(id, userId);
            TempData["Success"] = "Категорията е изтрита успешно.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}

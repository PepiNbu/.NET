using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public class CategoryService(AppDbContext db) : ICategoryService
{
    public async Task<IEnumerable<Category>> GetAvailableAsync(string userId)
        => await db.Categories
            .Where(c => c.IsDefault || c.UserId == userId)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();

    public async Task<Category> GetByIdAsync(int id, string userId)
    {
        var category = await db.Categories.FindAsync(id)
                       ?? throw new InvalidOperationException("Категорията не е намерена.");

        // System categories are visible to everyone; custom ones only to their owner
        if (!category.IsDefault && category.UserId != userId)
            throw new InvalidOperationException("Категорията не е намерена.");

        return category;
    }

    public async Task<Category> CreateAsync(string userId, CategoryFormViewModel form)
    { 
        var nameExists = await db.Categories
            .AnyAsync(c => c.UserId == userId && c.Name.ToLower() == form.Name.ToLower());
        if (nameExists)
            throw new InvalidOperationException(
                $"Вече имате категория с наименование \"{form.Name}\".");

        var category = new Category
        {
            Name = form.Name,
            Icon = form.Icon,
            Type = form.Type,
            IsDefault = false,
            UserId = userId
        };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(int id, string userId, CategoryFormViewModel form)
    {
        var category = await GetByIdAsync(id, userId);

        if (category.IsDefault)
            throw new InvalidOperationException("Системните категории не могат да се редактират.");

        if (category.Type != form.Type)
        {
            bool hasTransactions = await db.Transactions.AnyAsync(t => t.CategoryId == id);
            if (hasTransactions)
                throw new InvalidOperationException(
                    "Не може да промените типа на категория, която вече има транзакции.");
        }

        bool nameExists = await db.Categories
            .AnyAsync(c => c.UserId == userId &&
                           c.Name.ToLower() == form.Name.ToLower() &&
                           c.Id != id);
        if (nameExists)
            throw new InvalidOperationException(
                $"Вече имате категория с наименование \"{form.Name}\".");

        category.Name = form.Name;
        category.Icon = form.Icon;
        category.Type = form.Type;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var category = await GetByIdAsync(id, userId);

        if (category.IsDefault)
            throw new InvalidOperationException("Системните категории не могат да се изтриват.");

        bool hasTransactions = await db.Transactions.AnyAsync(t => t.CategoryId == id);
        if (hasTransactions)
            throw new InvalidOperationException(
                "Не може да изтриете категория с транзакции. Прехвърлете транзакциите към друга категория първо.");

        bool hasBudget = await db.Budgets.AnyAsync(b => b.CategoryId == id);
        if (hasBudget)
            throw new InvalidOperationException(
                "Не може да изтриете категория с активен бюджет. Изтрийте бюджета първо.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
}

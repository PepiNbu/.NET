using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Entities;
using PFT.Models.Enums;
using PFT.Models.ViewModels;

namespace PFT.Services;

public class TransactionService(AppDbContext db) : ITransactionService
{
    // ── Queries ───────────────────────────────────────────────────────────────

    public async Task<PagedResult<Transaction>> GetFilteredAsync(string userId, TransactionFilterViewModel filter)
    {
        var query = db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.ToAccount)
            .Where(t => t.UserId == userId);

        if (filter.DateFrom.HasValue)
            query = query.Where(t => t.Date >= filter.DateFrom.Value);
        if (filter.DateTo.HasValue)
            query = query.Where(t => t.Date <= filter.DateTo.Value);
        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        if (filter.AccountId.HasValue)
            query = query.Where(t => t.AccountId == filter.AccountId.Value || t.ToAccountId == filter.AccountId.Value);
        if (filter.Type.HasValue)
            query = query.Where(t => t.Type == filter.Type.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Transaction>
        {
            Items = items,
            TotalCount = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<IEnumerable<Transaction>> GetRecentAsync(string userId, int count)
        => await db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();

    public async Task<decimal> GetMonthlyTotalAsync(string userId, TransactionType type, int month, int year)
        => await db.Transactions
               .Where(t => t.UserId == userId &&
                           t.Type == type &&
                           t.Date.Month == month &&
                           t.Date.Year == year)
               .SumAsync(t => (decimal?)t.Amount) ?? 0;

    public async Task<Transaction> GetByIdAsync(int id, string userId)
        => await db.Transactions
               .Include(t => t.Account)
               .Include(t => t.Category)
               .Include(t => t.ToAccount)
               .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId)
           ?? throw new InvalidOperationException("Транзакцията не е намерена.");

    // ── Mutations ─────────────────────────────────────────────────────────────

    public async Task CreateAsync(string userId, TransactionFormViewModel form)
    {
        ValidateForm(form);

        await using var dbTx = await db.Database.BeginTransactionAsync();

        int? categoryId = await ResolveCategoryIdAsync(form);

        var tx = new Transaction
        {
            UserId = userId,
            AccountId = form.AccountId,
            ToAccountId = form.Type == TransactionType.Transfer ? form.ToAccountId : null,
            CategoryId = categoryId,
            Amount = form.Amount,
            Type = form.Type,
            Note = form.Note ?? string.Empty,
            Date = form.Date
        };

        db.Transactions.Add(tx);
        await ApplyBalanceEffectAsync(tx);
        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
    }

    public async Task UpdateAsync(int id, string userId, TransactionFormViewModel form)
    {
        ValidateForm(form);

        await using var dbTx = await db.Database.BeginTransactionAsync();

        var tx = await GetByIdAsync(id, userId);

        // Reverse the old balance effect before applying the new one
        await ReverseBalanceEffectAsync(tx);

        // Update all editable fields
        tx.AccountId    = form.AccountId;
        tx.ToAccountId  = form.Type == TransactionType.Transfer ? form.ToAccountId : null;
        tx.CategoryId   = await ResolveCategoryIdAsync(form);
        tx.Amount       = form.Amount;
        tx.Type         = form.Type;
        tx.Note         = form.Note ?? string.Empty;
        tx.Date         = form.Date;

        // Apply the new balance effect with the updated values
        await ApplyBalanceEffectAsync(tx);

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        await using var dbTx = await db.Database.BeginTransactionAsync();

        var tx = await GetByIdAsync(id, userId);
        await ReverseBalanceEffectAsync(tx);
        db.Transactions.Remove(tx);
        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private static void ValidateForm(TransactionFormViewModel form)
    {
        if (form.Date > DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException("Датата не може да е в бъдещето.");

        if (form.Type == TransactionType.Transfer)
        {
            if (form.ToAccountId == null)
                throw new InvalidOperationException("Преводът изисква целева сметка.");
            if (form.ToAccountId == form.AccountId)
                throw new InvalidOperationException("Изходящата и целевата сметка трябва да са различни.");
        }
    }

    private async Task<int?> ResolveCategoryIdAsync(TransactionFormViewModel form)
    {
        if (form.Type == TransactionType.Transfer)
        {
            return await db.Categories
                .Where(c => c.Name == "Превод" && c.IsDefault)
                .Select(c => (int?)c.Id)
                .SingleOrDefaultAsync();
        }
        return form.CategoryId;
    }

    private async Task ApplyBalanceEffectAsync(Transaction tx)
    {
        var account = await db.Accounts.FindAsync(tx.AccountId)
                      ?? throw new InvalidOperationException("Сметката не е намерена.");

        switch (tx.Type)
        {
            case TransactionType.Income:
                account.Balance += tx.Amount;
                break;

            case TransactionType.Expense:
                if (account.Type != AccountType.CreditCard && account.Balance < tx.Amount)
                    throw new InvalidOperationException(
                        $"Недостатъчен баланс в сметка \"{account.Name}\". Наличен: {account.Balance:N2} {account.Currency}.");
                account.Balance -= tx.Amount;
                break;

            case TransactionType.Transfer:
                if (account.Type != AccountType.CreditCard && account.Balance < tx.Amount)
                    throw new InvalidOperationException($"Недостатъчен баланс в сметка \"{account.Name}\". Наличен: {account.Balance:N2} {account.Currency}.");
                account.Balance -= tx.Amount;
                var target = await db.Accounts.FindAsync(tx.ToAccountId) ?? throw new InvalidOperationException("Целевата сметка не е намерена.");
                target.Balance += tx.Amount;
                break;
        }
    }

    private async Task ReverseBalanceEffectAsync(Transaction tx)
    {
        var account = await db.Accounts.FindAsync(tx.AccountId)
                      ?? throw new InvalidOperationException("Сметката не е намерена.");

        switch (tx.Type)
        {
            case TransactionType.Income:
                account.Balance -= tx.Amount;
                break;

            case TransactionType.Expense:
                account.Balance += tx.Amount;
                break;

            case TransactionType.Transfer:
                account.Balance += tx.Amount;
                var target = await db.Accounts.FindAsync(tx.ToAccountId)
                             ?? throw new InvalidOperationException("Целевата сметка не е намерена.");
                target.Balance -= tx.Amount;
                break;
        }
    }
}
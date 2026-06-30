using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public class AccountService(AppDbContext db) : IAccountService
{
    public async Task<IEnumerable<Account>> GetAllAsync(string userId)
        => await db.Accounts
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Name)
            .ToListAsync();

    public async Task<Account> GetByIdAsync(int id, string userId)
        => await db.Accounts
               .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId)
           ?? throw new InvalidOperationException("Сметката не е намерена.");

    public async Task<Account> CreateAsync(string userId, AccountFormViewModel form)
    {
        var account = new Account
        {
            UserId = userId,
            Name = form.Name,
            Type = form.Type,
            Balance = form.InitialBalance,
            Currency = form.Currency.ToUpper()
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    public async Task UpdateAsync(int id, string userId, AccountFormViewModel form)
    {
        var account = await GetByIdAsync(id, userId);
        account.Name = form.Name;
        account.Type = form.Type;
        account.Currency = form.Currency.ToUpper();
        // Balance is not editable via the form — it is managed by TransactionService
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var account = await GetByIdAsync(id, userId);
        bool hasTransactions = await db.Transactions.AnyAsync(t => t.AccountId == id || t.ToAccountId == id);
        if (hasTransactions)
            throw new InvalidOperationException(
                "Не може да изтриете сметка с транзакции. Изтрийте или прехвърлете транзакциите първо.");
        db.Accounts.Remove(account);
        await db.SaveChangesAsync();
    }
}

using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public interface ITransactionService
{
    Task<PagedResult<Transaction>> GetFilteredAsync(string userId, TransactionFilterViewModel filter);
    Task<IEnumerable<Transaction>> GetRecentAsync(string userId, int count);
    Task<decimal> GetMonthlyTotalAsync(string userId, PFT.Models.Enums.TransactionType type, int month, int year);
    Task<Transaction> GetByIdAsync(int id, string userId);
    Task CreateAsync(string userId, TransactionFormViewModel form);
    Task UpdateAsync(int id, string userId, TransactionFormViewModel form);
    Task DeleteAsync(int id, string userId);
}

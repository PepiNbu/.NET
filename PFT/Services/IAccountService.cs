using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public interface IAccountService
{
    Task<IEnumerable<Account>> GetAllAsync(string userId);
    Task<Account> GetByIdAsync(int id, string userId);
    Task<Account> CreateAsync(string userId, AccountFormViewModel form);
    Task UpdateAsync(int id, string userId, AccountFormViewModel form);
    Task DeleteAsync(int id, string userId);
}

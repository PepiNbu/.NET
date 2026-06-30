using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public interface IBudgetService
{
    Task<IEnumerable<Budget>> GetAllAsync(string userId, int month, int year);
    Task<IEnumerable<BudgetProgressViewModel>> GetProgressAsync(string userId, int month, int year);
    Task<Budget> GetByIdAsync(int id, string userId);
    Task CreateAsync(string userId, BudgetFormViewModel form);
    Task UpdateAsync(int id, string userId, BudgetFormViewModel form);
    Task DeleteAsync(int id, string userId);
}

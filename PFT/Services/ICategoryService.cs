using PFT.Models.Entities;
using PFT.Models.ViewModels;

namespace PFT.Services;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAvailableAsync(string userId);
    Task<Category> GetByIdAsync(int id, string userId);
    Task<Category> CreateAsync(string userId, CategoryFormViewModel form);
    Task UpdateAsync(int id, string userId, CategoryFormViewModel form);
    Task DeleteAsync(int id, string userId);
}

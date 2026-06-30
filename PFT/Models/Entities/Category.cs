using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.Entities;

public class Category
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(10)]
    public string Icon { get; set; } = "💰";
    public CategoryType Type { get; set; }
    public bool IsDefault { get; set; }

    // null = system category; populated = user-created custom category
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}

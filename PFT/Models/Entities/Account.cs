using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.Entities;

public class Account
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public decimal Balance { get; set; }
    [MaxLength(3)]
    public string Currency { get; set; } = "EUR";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.Entities;

public class Transaction
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int AccountId { get; set; }
    public int? CategoryId { get; set; }   // null only for Transfer — auto-set by service
    public int? ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    [MaxLength(500)]
    public string Note { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Category? Category { get; set; }
    public Account? ToAccount { get; set; }
}

using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.ViewModels;

public class TransactionFormViewModel
{
    [Required(ErrorMessage = "Сметката е задължителна")]
    [Display(Name = "Сметка")]
    public int AccountId { get; set; }

    [Display(Name = "Целева сметка (само при превод)")]
    public int? ToAccountId { get; set; }

    [Display(Name = "Категория")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Сумата е задължителна")]
    [Range(0.01, 1_000_000, ErrorMessage = "Сумата трябва да е между 0.01 и 1 000 000")]
    [Display(Name = "Сума")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Типът е задължителен")]
    [Display(Name = "Тип")]
    public TransactionType Type { get; set; }

    [StringLength(500, ErrorMessage = "Бележката не може да надвишава 500 символа")]
    [Display(Name = "Бележка")]
    public string? Note { get; set; }

    [Required(ErrorMessage = "Датата е задължителна")]
    [Display(Name = "Дата")]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

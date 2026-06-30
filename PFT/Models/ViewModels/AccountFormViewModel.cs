using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.ViewModels;

public class AccountFormViewModel
{
    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Името трябва да е между 1 и 100 символа")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Типът е задължителен")]
    [Display(Name = "Тип")]
    public AccountType Type { get; set; }

    [Required(ErrorMessage = "Валутата е задължителна")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Въведете валутен код (напр. EUR)")]
    [Display(Name = "Валута")]
    public string Currency { get; set; } = "EUR";

    [Range(0, 1_000_000, ErrorMessage = "Началният баланс трябва да е между 0 и 1 000 000")]
    [Display(Name = "Начален баланс")]
    public decimal InitialBalance { get; set; }
}

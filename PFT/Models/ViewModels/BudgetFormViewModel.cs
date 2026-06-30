using System.ComponentModel.DataAnnotations;

namespace PFT.Models.ViewModels;

public class BudgetFormViewModel
{
    [Required(ErrorMessage = "Категорията е задължителна")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Лимитът е задължителен")]
    [Range(0.01, 1_000_000, ErrorMessage = "Лимитът трябва да е между 0.01 и 1 000 000")]
    [Display(Name = "Месечен лимит")]
    public decimal MonthlyLimit { get; set; }

    [Required(ErrorMessage = "Месецът е задължителен")]
    [Range(1, 12, ErrorMessage = "Невалиден месец")]
    [Display(Name = "Месец")]
    public int Month { get; set; } = DateTime.Today.Month;

    [Required(ErrorMessage = "Годината е задължителна")]
    [Range(2000, 2100, ErrorMessage = "Невалидна година")]
    [Display(Name = "Година")]
    public int Year { get; set; } = DateTime.Today.Year;
}

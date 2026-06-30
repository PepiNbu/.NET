using System.ComponentModel.DataAnnotations;
using PFT.Models.Enums;

namespace PFT.Models.ViewModels;

public class CategoryFormViewModel
{
    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Името трябва да е между 1 и 50 символа")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Иконата е задължителна")]
    [StringLength(10)]
    [Display(Name = "Икона (emoji)")]
    public string Icon { get; set; } = "💰";

    [Required(ErrorMessage = "Типът е задължителен")]
    [Display(Name = "Тип")]
    public CategoryType Type { get; set; }
}

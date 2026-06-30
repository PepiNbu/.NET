using PFT.Models.Enums;

namespace PFT.Models.ViewModels;

public class TransactionFilterViewModel
{
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public int? CategoryId { get; set; }
    public int? AccountId { get; set; }
    public TransactionType? Type { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

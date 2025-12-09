namespace ExpenseTracker.Application.Dto;

public class TransactionCreateDto
{
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public int ExpenseCategoryId { get; set; }
}

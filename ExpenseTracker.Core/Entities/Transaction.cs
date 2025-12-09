namespace ExpenseTracker.Core.Entities;
public class Transaction
{
    public int Id { get; set; }

    public DateTime TransactionDate { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public int ExpenseCategoryId { get; set; }

    public ExpenseCategory ExpenseCategory { get; set; }

    public bool IsDeleted { get; set; } = false;
}

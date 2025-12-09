namespace ExpenseTracker.Application.Dto;

public class BudgetVsActualDto
{
    public int ExpenseCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public decimal AllocatedAmount { get; set; }
    public decimal SpentAmount { get; set; }

    public decimal RemainingAmount { get; set; }
    public bool IsOverBudget { get; set; }
}

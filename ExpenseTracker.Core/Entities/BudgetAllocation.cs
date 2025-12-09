namespace ExpenseTracker.Core.Entities;
public class BudgetAllocation
{
    public int Id { get; set; }

    public int SalaryId { get; set; }
    public Salary Salary { get; set; }

    public int ExpenseCategoryId { get; set; }
    public ExpenseCategory ExpenseCategory { get; set; }

    // Example: 20%, 30% etc.
    public decimal AllocationPercentage { get; set; }

    // Auto-calculated from Net Salary
    public decimal AllocatedAmount { get; set; }
}

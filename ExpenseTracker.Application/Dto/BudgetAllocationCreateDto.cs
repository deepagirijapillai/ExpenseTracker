namespace ExpenseTracker.Application.DTOs;
public class BudgetAllocationCreateDto
{
    public int ExpenseCategoryId { get; set; }
    public decimal AllocationPercentage { get; set; }
}

namespace ExpenseTracker.Application.Dto;

public class MonthlyCategorySummaryDto
{
    public int ExpenseCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

namespace ExpenseTracker.Application.Dto;

public class LoanOverviewDto
{
    public int LoanId { get; set; }
    public string LoanName { get; set; } = string.Empty;
    public decimal LoanAmount { get; set; }
    public float InterestRate { get; set; }
    public int TermInMonths { get; set; }
    public DateTime StartDate { get; set; }
    public decimal EmiAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal RemainingPrincipal { get; set; }
    public decimal TotalInterestPaid { get; set; }
    public int MonthsRemaining { get; set; }
    public decimal PercentPaid { get; set; }   // 0-100
}

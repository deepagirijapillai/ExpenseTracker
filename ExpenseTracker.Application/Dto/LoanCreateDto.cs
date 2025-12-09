namespace ExpenseTracker.Application.Dto;

public class LoanCreateDto
{
    public string LoanName { get; set; } = string.Empty;
    public decimal LoanAmount { get; set; }
    public float InterestRate { get; set; }   // annual %
    public int TermInMonths { get; set; }
    public DateTime StartDate { get; set; }
}

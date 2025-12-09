namespace ExpenseTracker.Core.Entities;

public class Loan
{
    public int Id { get; set; }

    public string LoanName { get; set; } = string.Empty;

    public decimal LoanAmount { get; set; }

    public float InterestRate { get; set; }   // Annual %

    public int TermInMonths { get; set; }

    public DateTime StartDate { get; set; }

    public decimal EmiAmount { get; set; }

    public decimal TotalPaidAmount { get; set; } = 0;

    public bool IsClosed { get; set; } = false;

    public bool IsDeleted { get; set; } = false;

    public ICollection<LoanPayment> Payments { get; set; }
}

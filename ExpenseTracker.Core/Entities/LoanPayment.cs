namespace ExpenseTracker.Core.Entities;

public class LoanPayment
{
    public int Id { get; set; }

    public int LoanId { get; set; }
    public Loan Loan { get; set; }

    public DateTime PaymentDate { get; set; }

    public decimal EmiAmount { get; set; }

    public decimal PrincipalPaid { get; set; }

    public decimal InterestPaid { get; set; }

    public bool IsDeleted { get; set; } = false;
}

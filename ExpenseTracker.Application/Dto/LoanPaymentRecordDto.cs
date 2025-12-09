namespace ExpenseTracker.Application.Dto;

public class LoanPaymentRecordDto
{
    public int LoanId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal AmountPaid { get; set; }   // typically equal to EMI, but could be extra
}

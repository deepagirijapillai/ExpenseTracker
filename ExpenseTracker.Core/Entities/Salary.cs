namespace ExpenseTracker.Core.Entities;

public class Salary
{
    public int Id { get; set; }

    // ✅ Only the actual credited amount
    public decimal NetSalary { get; set; }

    // ✅ Track month for reports
    public int Month { get; set; }   // 1–12
    public int Year { get; set; }    // 2025, 2026 etc.

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

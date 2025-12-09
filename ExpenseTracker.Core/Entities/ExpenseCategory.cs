namespace ExpenseTracker.Core.Entities;

public class ExpenseCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsDefault { get; set; }  // Food, Rent, EMI etc.

    public bool IsActive { get; set; } = true; // Soft delete

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

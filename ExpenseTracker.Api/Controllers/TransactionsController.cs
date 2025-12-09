using ExpenseTracker.Application.Dto;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ExpenseTrackerDbContext _context;

    public TransactionsController(ExpenseTrackerDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransaction(TransactionCreateDto transactionCreateDto)
    {
        var transaction = new Transaction()
        {
            TransactionDate = transactionCreateDto.TransactionDate,
            Amount = transactionCreateDto.Amount,
            Description = transactionCreateDto.Description,
            ExpenseCategoryId = transactionCreateDto.ExpenseCategoryId,
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return Ok(transaction);
    }

    [HttpGet("by-month")]
    public async Task<IActionResult> GetTransactionByMonth(int year, int month)
    {
        var transactionByMonth = _context.Transactions
            .Where(t => !t.IsDeleted && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .Include(t => t.ExpenseCategory)
            .ToList();

        return Ok(transactionByMonth);
    }

    [HttpGet("month-summary")]
    public async Task<IActionResult> GetMonthlySummary(int year, int month)
    {
        var transactionMonthSummary = await _context.Transactions
            .Where(t => !t.IsDeleted && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .Include(t => t.ExpenseCategory)
            .GroupBy(t => new { t.ExpenseCategoryId, t.ExpenseCategory.Name })
            .Select(g => new MonthlyCategorySummaryDto { ExpenseCategoryId = g.Key.ExpenseCategoryId, CategoryName = g.Key.Name, TotalAmount = g.Sum(s => s.Amount) })
            .ToListAsync();

        return Ok(transactionMonthSummary);
    }

    [HttpGet("budget-vs-actual")]
    public async Task<IActionResult> GetBudgetVsActual(int year, int month)
    {
        var salary = await _context.Salaries.FirstOrDefaultAsync(s => s.Year == year && s.Month == month);

        if (salary == null) return BadRequest($"salary missing for {year}/{month}");

        var data = await _context.BudgetAllocations
            .Where(b => b.SalaryId == salary.Id)
            .Include(b => b.ExpenseCategory)
            .Select(b => new BudgetVsActualDto
            {
                ExpenseCategoryId = b.ExpenseCategoryId,
                CategoryName = b.ExpenseCategory.Name,
                AllocatedAmount = b.AllocatedAmount,
                SpentAmount = _context.Transactions
                    .Where(s => !s.IsDeleted &&
                           s.ExpenseCategoryId == b.ExpenseCategoryId &&
                           s.TransactionDate.Year == year &&
                           s.TransactionDate.Month == month)
                    .Sum(s => (decimal?)s.Amount) ?? 0,
                RemainingAmount = b.AllocatedAmount - (_context.Transactions
                    .Where(s => !s.IsDeleted &&
                           s.ExpenseCategoryId == b.ExpenseCategoryId &&
                           s.TransactionDate.Year == year &&
                           s.TransactionDate.Month == month)
                    .Sum(s => (decimal?)s.Amount) ?? 0),
                IsOverBudget = (_context.Transactions
                    .Where(s => !s.IsDeleted &&
                           s.ExpenseCategoryId == b.ExpenseCategoryId &&
                           s.TransactionDate.Year == year &&
                           s.TransactionDate.Month == month)
                    .Sum(s => (decimal?)s.Amount) ?? 0) > b.AllocatedAmount
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpDelete("id")]
    public async Task<IActionResult> SoftDelete(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null) return BadRequest("Transactionn not found");
        transaction.IsDeleted = true;
        await _context.SaveChangesAsync();
        return Ok("Transaction Deleted Successfully");
    }

}

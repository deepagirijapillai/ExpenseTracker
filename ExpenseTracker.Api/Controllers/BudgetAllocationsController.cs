using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetAllocationsController : ControllerBase
{
    private readonly ExpenseTrackerDbContext _context;

    public BudgetAllocationsController(ExpenseTrackerDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ViewGetAllocations()
    {
        var budgetAllocations = await _context.BudgetAllocations
            .Include(c => c.ExpenseCategory)
            .Include(c => c.Salary)
            .ToListAsync();

        return Ok(budgetAllocations);
    }

    [HttpPost]
    public async Task<IActionResult> AllocateBudget(List<BudgetAllocationCreateDto> budgetAllocations)
    {
        if (!budgetAllocations.Any())
        {
            return BadRequest("No allocation provided");
        }
        var salary = await _context.Salaries
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync();

        if (salary == null) { return BadRequest("Salary not set"); }

        var entities = new List<BudgetAllocation>();

        foreach (var allocation in budgetAllocations)
        {
            var entity = new BudgetAllocation
            {
                SalaryId = salary.Id,
                ExpenseCategoryId = allocation.ExpenseCategoryId,
                AllocationPercentage = allocation.AllocationPercentage,
                AllocatedAmount = salary.NetSalary * allocation.AllocationPercentage / 100
            };
            entities.Add(entity);
        }
        _context.BudgetAllocations.AddRange(entities);
        await _context.SaveChangesAsync();

        return Ok(budgetAllocations);
    }

    [HttpGet("remaining")]
    public async Task<IActionResult> GetRemainingAllocation()
    {
        var salary = await _context.Salaries.OrderByDescending(c => c.CreatedAt).FirstOrDefaultAsync();

        if (salary == null) { return BadRequest("Salary not set"); }

        var allocated = await _context.BudgetAllocations.Where(b => b.SalaryId == salary.Id).SumAsync(x => x.AllocatedAmount);

        var balance = salary.NetSalary - allocated;

        return Ok(new { NetSalary = salary.NetSalary, AllocatedAmount = allocated, RemainingAmount = balance });
    }
}

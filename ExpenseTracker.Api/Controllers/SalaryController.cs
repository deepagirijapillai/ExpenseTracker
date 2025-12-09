using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalaryController : ControllerBase
{
    private readonly ExpenseTrackerDbContext _context;

    public SalaryController(ExpenseTrackerDbContext context)
    {
        _context = context;
    }

    [HttpGet("{month}/{year}")]
    public async Task<IActionResult> GetSalary(int month, int year)
    {
        var salary = await _context.Salaries
            .FirstOrDefaultAsync(x => x.Month == month && x.Year == year);

        return Ok(salary);
    }

    [HttpPost]
    public async Task<IActionResult> SaveSalary(Salary salary)
    {
        _context.Salaries.Add(salary);
        await _context.SaveChangesAsync();

        return Ok(salary);
    }
}

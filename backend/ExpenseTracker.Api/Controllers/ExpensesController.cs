using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController(AppDbContext db, IReceiptScannerService scanner) : ControllerBase
{
    // GET: api/expenses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Expense>>> GetAll()
    {
        var expenses = await db.Expenses
            .OrderByDescending(e => e.Date)
            .ToListAsync();
        return Ok(expenses);
    }

    // POST: api/expenses/scan?lang=es
    [HttpPost("scan")]
    public async Task<ActionResult<ReceiptScanResult>> ScanReceipt(IFormFile file, [FromQuery] string lang = "es")
    {
        if (file is null || file.Length == 0)
            return BadRequest("No image file uploaded.");

        try
        {
            var result = await scanner.ScanReceiptAsync(file, lang);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error scanning receipt: {ex.Message}");
        }
    }


    // POST: api/expenses
    [HttpPost]
    public async Task<ActionResult<Expense>> Create(Expense expense)
    {
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = expense.Id }, expense);
    }

    // DELETE: api/expenses/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var expense = await db.Expenses.FindAsync(id);
        if (expense is null) return NotFound();

        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

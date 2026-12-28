using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceMatcher.Api.Data;
using ResourceMatcher.Api.Models;
namespace ResourceMatcher.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<Employee>>> GetAll(CancellationToken ct) => Ok(await db.Employees.OrderBy(x => x.Name).ToListAsync(ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<Employee>> Get(int id, CancellationToken ct) => await db.Employees.FindAsync([id], ct) is { } e ? Ok(e) : NotFound();
    [HttpPost] public async Task<ActionResult<Employee>> Create(Employee employee, CancellationToken ct)
    {
        employee.Id = 0; employee.CreatedAtUtc = DateTime.UtcNow;
        db.Employees.Add(employee);
        try { await db.SaveChangesAsync(ct); } catch (DbUpdateException) { return Conflict(new { message = "An employee with this email already exists." }); }
        return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
    }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, Employee input, CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([id], ct); if (e is null) return NotFound();
        e.Name=input.Name; e.Email=input.Email; e.Designation=input.Designation; e.ExperienceYears=input.ExperienceYears; e.Skills=input.Skills; e.Summary=input.Summary; e.IsAvailable=input.IsAvailable;
        try { await db.SaveChangesAsync(ct); } catch (DbUpdateException) { return Conflict(new { message = "An employee with this email already exists." }); }
        return NoContent();
    }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { var e=await db.Employees.FindAsync([id],ct); if(e is null)return NotFound(); db.Remove(e); await db.SaveChangesAsync(ct); return NoContent(); }
}

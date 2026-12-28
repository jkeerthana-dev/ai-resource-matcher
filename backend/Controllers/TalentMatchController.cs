using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceMatcher.Api.Data;
using ResourceMatcher.Api.Models;
using ResourceMatcher.Api.Services;
namespace ResourceMatcher.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class TalentMatchController(AppDbContext db, AiService ai) : ControllerBase
{
    [HttpPost("find-best-candidates")]
    public async Task<ActionResult<IEnumerable<CandidateMatch>>> FindBestCandidates(MatchRequest request, CancellationToken ct)
    {
        var employees = await db.Employees.Where(x => x.IsAvailable).ToListAsync(ct);
        var matches = await ai.MatchAsync(request.JobDescription, employees, request.Top, ct);
        return Ok(new { provider = ai.IsConfigured ? "OpenAI" : "KeywordFallback", count = matches.Count, matches });
    }
    [HttpPost("search")]
    public async Task<ActionResult<IEnumerable<CandidateMatch>>> Search(MatchRequest request, CancellationToken ct) => await FindBestCandidates(request, ct);

    [HttpGet("generate-profile/{employeeId:int}")]
    public async Task<ActionResult<GeneratedText>> GenerateProfile(int employeeId, CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([employeeId], ct); if (e is null) return NotFound();
        var content = await ai.GenerateAsync("Write a concise, professional technical candidate profile for a client submission. Include a headline, summary, core skills and experience. Do not add facts.", e, ct);
        return Ok(new GeneratedText(e.Id, content, ai.IsConfigured ? "OpenAI" : "DemoFallback"));
    }
    [HttpGet("generate-submission/{employeeId:int}")]
    public async Task<ActionResult<GeneratedText>> GenerateSubmission(int employeeId, CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([employeeId], ct); if (e is null) return NotFound();
        var content = await ai.GenerateAsync("Draft a polished email to a client submitting this candidate for a relevant technical role. Include a subject and concise body. Use placeholders for role/client details that are not supplied. Do not invent facts.", e, ct);
        return Ok(new GeneratedText(e.Id, content, ai.IsConfigured ? "OpenAI" : "DemoFallback"));
    }
}

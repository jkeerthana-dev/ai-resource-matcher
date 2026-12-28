namespace ResourceMatcher.Api.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Designation { get; set; } = "";
    public int ExperienceYears { get; set; }
    public string Skills { get; set; } = ""; // Comma-separated skills for a simple portfolio demo.
    public string Summary { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

using System.ComponentModel.DataAnnotations;
namespace ResourceMatcher.Api.Models;

public class MatchRequest
{
    [Required, MinLength(30)] public string JobDescription { get; set; } = "";
    [Range(1, 20)] public int Top { get; set; } = 5;
}
public record CandidateMatch(int EmployeeId, string Name, string Designation, int ExperienceYears,
    string[] Skills, double MatchPercentage, string MatchReason, string[] MatchedSkills, string[] MissingSkills);
public record GeneratedText(int EmployeeId, string Content, string Provider);

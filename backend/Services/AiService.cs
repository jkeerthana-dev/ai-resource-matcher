using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ResourceMatcher.Api.Models;
namespace ResourceMatcher.Api.Services;

public class AiService(HttpClient http, IConfiguration config, ILogger<AiService> logger)
{
    private string? ApiKey => config["OpenAI:ApiKey"];
    private string Model => config["OpenAI:Model"] ?? "gpt-4.1-mini";
    private string Url => config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1/chat/completions";
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);

    public async Task<List<CandidateMatch>> MatchAsync(string jobDescription, IReadOnlyList<Employee> employees, int top, CancellationToken ct)
    {
        if (!IsConfigured) return FallbackMatch(jobDescription, employees, top);
        var candidates = employees.Select(e => new { e.Id, e.Name, e.Designation, e.ExperienceYears, Skills = Split(e.Skills), e.Summary }).ToList();
        var system = "You are a careful technical recruiter assistant. Match candidates only using supplied employee data. Do not invent experience or skills. Return strict JSON: {\"matches\":[{\"employeeId\":1,\"matchPercentage\":88,\"matchReason\":\"...\",\"matchedSkills\":[\"...\"],\"missingSkills\":[\"...\"]}]}. Scores are advisory, not hiring decisions. Return at most the requested number, highest first.";
        var user = JsonSerializer.Serialize(new { jobDescription, top, candidates });
        try
        {
            using var response = await SendChatAsync(system, user, ct);
            var raw = await response.Content.ReadAsStringAsync(ct);
            response.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(raw);
            var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "{}";
            content = CleanJson(content);
            using var resultDoc = JsonDocument.Parse(content);
            var result = new List<CandidateMatch>();
            foreach (var item in resultDoc.RootElement.GetProperty("matches").EnumerateArray())
            {
                var id = item.GetProperty("employeeId").GetInt32();
                var employee = employees.FirstOrDefault(x => x.Id == id);
                if (employee is null) continue;
                var skills = Split(employee.Skills);
                var matched = ReadStrings(item, "matchedSkills");
                var missing = ReadStrings(item, "missingSkills");
                result.Add(new CandidateMatch(id, employee.Name, employee.Designation, employee.ExperienceYears, skills,
                    Math.Clamp(item.GetProperty("matchPercentage").GetDouble(), 0, 100),
                    item.GetProperty("matchReason").GetString() ?? "Relevant experience and skills.", matched, missing));
            }
            return result.OrderByDescending(x => x.MatchPercentage).Take(top).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            logger.LogWarning(ex, "AI matching failed; using transparent keyword fallback.");
            return FallbackMatch(jobDescription, employees, top);
        }
    }

    public async Task<string> GenerateAsync(string instruction, object data, CancellationToken ct)
    {
        if (!IsConfigured) return $"DEMO MODE — configure OpenAI:ApiKey to generate this with an LLM.\n\n{instruction}\n\nSource data:\n{JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true })}";
        try
        {
            using var response = await SendChatAsync("You are an assistant for an IT staffing team. Use only supplied facts. Never invent qualifications, dates, client names or achievements. Clearly label missing information.", instruction + "\n\nDATA:\n" + JsonSerializer.Serialize(data), ct);
            var raw = await response.Content.ReadAsStringAsync(ct);
            response.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "No content returned.";
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "OpenAI generation failed.");
            throw new InvalidOperationException("AI provider request failed. Check the API key, model and network settings.");
        }
    }

    private async Task<HttpResponseMessage> SendChatAsync(string system, string user, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(new { model = Model, temperature = 0.2, messages = new[] { new { role = "system", content = system }, new { role = "user", content = user } } }), Encoding.UTF8, "application/json");
        return await http.SendAsync(request, ct);
    }

    private static List<CandidateMatch> FallbackMatch(string jd, IReadOnlyList<Employee> employees, int top)
    {
        var tokens = Tokenize(jd);
        var normalizedJob = Normalize(jd);
        var requiredSkills = employees.SelectMany(e => Split(e.Skills)).Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(skill => SkillAppears(skill, normalizedJob, tokens)).ToArray();
        var results = employees.Select(e =>
        {
            var skills = Split(e.Skills);
            var matched = skills.Where(s => requiredSkills.Contains(s, StringComparer.OrdinalIgnoreCase)).ToArray();
            var missing = requiredSkills.Except(matched, StringComparer.OrdinalIgnoreCase).ToArray();
            var denominator = Math.Max(1, requiredSkills.Length);
            var skillScore = matched.Length * 80d / denominator;
            var experienceScore = Math.Min(e.ExperienceYears, 10) * 2d;
            var score = Math.Clamp(skillScore + experienceScore, 0, 100);
            return new CandidateMatch(e.Id, e.Name, e.Designation, e.ExperienceYears, skills, Math.Round(score, 1),
                $"Keyword-based demo score: {matched.Length} of {requiredSkills.Length} recognised requirement skill(s) matched, plus an experience contribution. This is not an LLM assessment.", matched, missing);
        }).OrderByDescending(x => x.MatchPercentage).Take(top).ToList();
        return results;
    }
    private static string[] Split(string value) => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    private static bool SkillAppears(string skill, string normalizedJob, HashSet<string> tokens)
    {
        var normalizedSkill = Normalize(skill);
        if (normalizedJob.Contains(normalizedSkill, StringComparison.Ordinal)) return true;
        var skillTokens = Tokenize(skill);
        return skillTokens.Count > 0 && skillTokens.All(tokens.Contains);
    }
    private static HashSet<string> Tokenize(string value) => System.Text.RegularExpressions.Regex.Matches(value.ToLowerInvariant(), @"[a-z0-9+#.]+").Select(m => Normalize(m.Value)).Where(x => x.Length > 1).ToHashSet();
    private static string Normalize(string value) => value.ToLowerInvariant().Replace(" ", "").Trim();
    private static string CleanJson(string value) => value.Trim().Replace("```json", "").Replace("```", "").Trim();
    private static string[] ReadStrings(JsonElement e, string name) => e.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.Array ? p.EnumerateArray().Select(x => x.GetString() ?? "").ToArray() : [];
}

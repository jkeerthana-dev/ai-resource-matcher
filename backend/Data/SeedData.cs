using Microsoft.EntityFrameworkCore;
using ResourceMatcher.Api.Models;
namespace ResourceMatcher.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Employees.AnyAsync()) return;
        db.Employees.AddRange(
            new Employee { Name="Arun Kumar", Email="arun.kumar@example.com", Designation="Senior .NET Developer", ExperienceYears=6, Skills="C#, .NET 8, ASP.NET Core, Web API, SQL Server, Azure, Microservices, Docker", Summary="Builds scalable enterprise APIs and microservices. Experienced in Azure deployments and SQL performance tuning.", IsAvailable=true },
            new Employee { Name="Priya Raman", Email="priya.raman@example.com", Designation="Full Stack Developer", ExperienceYears=5, Skills="C#, .NET, React, TypeScript, SQL Server, Azure DevOps, REST API", Summary="Full-stack engineer delivering React applications backed by ASP.NET Core services.", IsAvailable=true },
            new Employee { Name="Karthik S", Email="karthik.s@example.com", Designation="Backend Engineer", ExperienceYears=4, Skills="Java, Spring Boot, PostgreSQL, AWS, Docker, Kubernetes", Summary="Backend engineer focused on distributed services and cloud-native deployments.", IsAvailable=true },
            new Employee { Name="Meena Joseph", Email="meena.joseph@example.com", Designation="Cloud Developer", ExperienceYears=7, Skills=".NET Core, C#, Azure Functions, Azure, SQL, Microservices, RabbitMQ", Summary="Cloud-focused .NET developer with event-driven architecture experience.", IsAvailable=false },
            new Employee { Name="Vignesh Raj", Email="vignesh.raj@example.com", Designation="Frontend Developer", ExperienceYears=3, Skills="React, JavaScript, CSS, HTML, Redux, TypeScript", Summary="Frontend developer building accessible and responsive web experiences.", IsAvailable=true },
            new Employee { Name="Divya Narayanan", Email="divya.n@example.com", Designation=".NET Developer", ExperienceYears=5, Skills="C#, ASP.NET Core, Web API, SQL Server, Entity Framework Core, Git", Summary="Develops REST APIs, database integrations and maintainable .NET applications.", IsAvailable=true }
        );
        await db.SaveChangesAsync();
    }
}

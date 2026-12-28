using Microsoft.EntityFrameworkCore;
using ResourceMatcher.Api.Data;
using ResourceMatcher.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient<AiService>(client => client.Timeout = TimeSpan.FromSeconds(60));
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy => policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseCors("Frontend");
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "AI Resource Matcher API" }));
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(db);
}
app.Run();

using System.Text.Json.Serialization;
using Campaigns.Application;
using Campaigns.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("frontend",
    policy => policy.WithOrigins("http://localhost:4200",
                "http://localhost:4201").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddDbContext<CampaignsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Campaigns")
        ?? "Data Source=campaigns.db"));
builder.Services.AddScoped<ICampaignRepository, CampaignRepository>();
builder.Services.AddScoped<CampaignService>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<CampaignsDbContext>().Database.EnsureCreatedAsync();

app.UseMiddleware<Campaigns.Api.Middleware.ExceptionHandlingMiddleware>();app.UseCors("frontend");
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

public partial class Program { }

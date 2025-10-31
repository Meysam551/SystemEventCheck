
using SEC.Domain.Contracts;
using SEC.Infrastructure.Repositories;
using SEC.Shred.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.Configure<PhiSettings>(builder.Configuration.GetSection("Phi"));

// ثبت سرویس Phi
builder.Services.AddScoped<IPhiService, PhiApiService>();

// ثبت HttpClient
builder.Services.AddHttpClient<IPhiService, PhiApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "SystemMonitor/1.0");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "System Monitor API v1");
        options.RoutePrefix = "swagger"; // آدرس: /swagger
        options.DocumentTitle = "System Monitor API Documentation";
        options.EnablePersistAuthorization();
        options.EnableFilter();
        options.DisplayRequestDuration();
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

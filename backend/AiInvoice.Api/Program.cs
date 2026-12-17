using AiInvoice.Application.Common.Interfaces;
using AiInvoice.Application.Invoices.Services;
using AiInvoice.Infrastructure.Invoices;
using AiInvoice.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<InvoiceDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register API services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Register Application and Infrastructure services
builder.Services.AddScoped<InvoiceService>();

builder.Services.AddScoped<IInvoiceRepository, SqlServerInvoiceRepository>();
builder.Services.AddSingleton<IInvoiceExtractionService, MockInvoiceExtractionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// Health check
app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "AI Invoice Processing API",
        Version = "1.0.0"
    });
});

app.Run();

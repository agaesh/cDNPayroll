using cDNPayroll.Application.Services;
using cDNPayroll.Application.Interfaces;
using cDNPayroll.Infrastructure;
using cDNPayroll.Infrastructure.Persistence;
using cDNPayroll.Infrastructure.Persistence.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeNoGenerator, EmployeeNoGenerator>();
builder.Services.AddScoped<DapperContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontEnd", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // Allow local dev frontend during development
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

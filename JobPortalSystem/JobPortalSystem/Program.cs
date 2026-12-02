using JobPortalSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;
using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IJobPostService, JobPostService>();

builder.Services.AddDbContext<JobPortalSystemWebApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

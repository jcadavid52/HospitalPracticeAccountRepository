using HospitalPracticeAccounts.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration.GetConnectionString("db")));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

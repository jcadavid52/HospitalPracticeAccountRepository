using FluentValidation;
using HospitalPracticeAccounts.Api.Middleware;
using HospitalPracticeAccounts.Infrastructure.Adapters.Account;
using HospitalPracticeAccounts.Infrastructure.DataSource;
using HospitalPracticeAccounts.Infrastructure.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration.GetConnectionString("db")));
builder.Services.AddIdentity<ApplicationAccount, IdentityRole>().AddEntityFrameworkStores<DataContext>().AddDefaultTokenProviders();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.Load("HospitalPracticeAccounts.Aplication"));
});

builder.Services.AddDomainServices();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<AppExceptionHandlerMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program { }

using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts;
using HospitalPracticeAccounts.Infrastructure.DataSource;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace HospitalPracticeAccounts.Api.Tests
{
    public class ApiApp<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private const string _accountApiPath = "/api/Account";

        public static string AccountApiPath { get; } = _accountApiPath;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<DataContext>));

                if (descriptor != null)
                    services.Remove(descriptor);
  
                services.AddDbContext<DataContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryTestDb");
                });

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                db.Database.EnsureCreated();
            });
        }

        public static void GenerateAutorization(HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
        }
    }
}
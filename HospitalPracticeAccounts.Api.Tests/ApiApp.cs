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
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace HospitalPracticeAccounts.Api.Tests
{
    public class ApiApp<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private const string _accountApiPath = "/api/Account";

        public static string AccountApiPath { get; } = _accountApiPath;

        private readonly AccountDataBuilder _accountDataBuilder;

        public ApiApp()
        {
            _accountDataBuilder = new AccountDataBuilder();
        }

        public async Task SeedDatabase(string email)
        {
            var serviceCollection = GetServiceCollection();
            using var scope = serviceCollection.CreateScope();
            var accountRepository = scope.ServiceProvider.GetRequiredService<IAccountRepository>();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();

            if (!context.AccountUsers.Any())
            {
                var account = _accountDataBuilder.WithEmail(email).Build();

                await accountRepository.AddAsync(account);
                await context.SaveChangesAsync();
            }
        }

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

        private IServiceProvider GetServiceCollection()
        {
            return Services;
        }
    }
}
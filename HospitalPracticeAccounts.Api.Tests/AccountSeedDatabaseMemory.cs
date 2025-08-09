using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using HospitalPracticeAccounts.Infrastructure.DataSource;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalPracticeAccounts.Api.Tests
{
    public class AccountSeedDatabaseMemory:ApiApp<Program>
    {
        private readonly AccountDataBuilder _accountDataBuilder;

        public Account Account { get; private set; } = new Account()
        {
            Id = Guid.NewGuid(),
            FullName = new FullName("defaultaccounttest"),
            Document = new Document("6005254485"),
            DocumentType = DocumentType.Cedula,
            Birthdate = new BirthDate(new DateOnly(1993, 1, 1)),
            PhoneNumber = new PhoneNumber("3125856565"),
            Email = new Email("defaultaccounttest@test.com"),
            Address = new Address("calle test 20"),
            Age = new Age(30),
            Password = new Password("Pasword123*"),
        };

        public AccountSeedDatabaseMemory()
        {
            _accountDataBuilder = new AccountDataBuilder();
        }

        public async Task SeedAccountDatabase(string email,string document)
        {
            var serviceCollection = GetServiceCollection();
            using var scope = serviceCollection.CreateScope();
            var accountRepository = scope.ServiceProvider.GetRequiredService<IAccountRepository>();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();

            var account = _accountDataBuilder
                            .WithEmail(email)
                            .WithDocument(document)
                            .Build();

            await accountRepository.CreateAsync(account);
            await context.SaveChangesAsync();

            Account = account;
        }

        public async Task SeedManyAccountsDatabase(int? amount = 10)
        {
            var serviceCollection = GetServiceCollection();
            using var scope = serviceCollection.CreateScope();
            var accountRepository = scope.ServiceProvider.GetRequiredService<IAccountRepository>();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();

            if (!context.AccountUsers.Any())
            {
                for (int i = 0; i < amount; i++)
                {
                    var account = _accountDataBuilder.WithEmail($"defaultaccounttest{i}@test.com").Build();
                    await accountRepository.CreateAsync(account);
                }
            }

            await context.SaveChangesAsync();
        }

        private IServiceProvider GetServiceCollection()
        {
            return Services;
        }
    }
}
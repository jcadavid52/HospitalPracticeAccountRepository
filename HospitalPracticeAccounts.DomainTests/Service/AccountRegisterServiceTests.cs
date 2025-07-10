using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using NSubstitute;

namespace HospitalPracticeAccounts.DomainTests.Service
{
    public class AccountRegisterServiceTests
    {
        private readonly IAccountRepository _accountRepository;
        private readonly AccountRegisterService _accountRegisterService;
        private readonly AccountDataBuilder _accountDataBuilder;

        public AccountRegisterServiceTests()
        {
            _accountRepository = Substitute.For<IAccountRepository>();
            _accountRegisterService = new AccountRegisterService(_accountRepository);
            _accountDataBuilder = new AccountDataBuilder();
        }

        [Fact]
        public async Task RegisterAccount_WithValidData_ReturnsRegisteredAccount()
        {
            var account = _accountDataBuilder.Build();
            _accountRepository.AddAsync(Arg.Any<Account>()).Returns(account);

            var accountResult = await _accountRegisterService.ExecuteAsync(account);

            Assert.NotNull(accountResult);
            Assert.Equal(account.Id,accountResult.Id);
            Assert.Equal(account.FullName,accountResult.FullName);
            Assert.Equal(account.Email,accountResult.Email);
            Assert.Equal(account.PhoneNumber,accountResult.PhoneNumber);
            Assert.Equal(account.Address,accountResult.Address);
            Assert.Equal(account.Password,accountResult.Password);
            Assert.Equal(account.ConfirmPassword,accountResult.ConfirmPassword);
        }
    }
}
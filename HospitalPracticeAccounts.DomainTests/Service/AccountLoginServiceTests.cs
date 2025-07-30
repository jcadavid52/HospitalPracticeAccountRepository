using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using NSubstitute;

namespace HospitalPracticeAccounts.DomainTests.Service
{
    public class AccountLoginServiceTests
    {
        private readonly IAccountRepository _accountRepository;
        private readonly AccountLoginService _accountLoginService;
        private readonly AccountDataBuilder _accountDataBuilder;

        public AccountLoginServiceTests()
        {
            _accountRepository = Substitute.For<IAccountRepository>();
            _accountLoginService = new AccountLoginService(_accountRepository);
            _accountDataBuilder = new AccountDataBuilder();
        }

        [Fact]
        public async Task Login_WithValidData_ReturnsAccount()
        {
            // Arrange
            var account = _accountDataBuilder.Build();
            var userName = account.Email.Value;
            var password = account.Password.Value;

            _accountRepository.LoginAsync(Arg.Any<string>(), Arg.Any<string>()).Returns(account);

            //Act
            var loginResult = await _accountLoginService.ExecuteAsync(userName,password);

            // Assert
            Assert.Equal(userName, loginResult.Email.Value);
            Assert.Equal(password, loginResult.Password.Value);
            Assert.NotNull(loginResult);
            Assert.IsType<Account>(loginResult);
        }
    }
}
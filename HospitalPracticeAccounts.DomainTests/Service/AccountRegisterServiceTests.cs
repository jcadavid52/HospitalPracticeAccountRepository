using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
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
        private readonly CreateAccountResponseDtoDataBuilder _createAccountResponseDtoDataBuilder;

        public AccountRegisterServiceTests()
        {
            _accountRepository = Substitute.For<IAccountRepository>();
            _accountRegisterService = new AccountRegisterService(_accountRepository);
            _accountDataBuilder = new AccountDataBuilder();
            _createAccountResponseDtoDataBuilder = new CreateAccountResponseDtoDataBuilder();
        }

        [Fact]
        public async Task RegisterAccount_WithValidData_ReturnsSuccessRegister()
        {
            // Arrange
            var account = _accountDataBuilder.Build();
            var createResponseBuilder = _createAccountResponseDtoDataBuilder
                                          .WithSuccess(true)
                                          .Build();

            // Act
            _accountRepository.GetDocumentAsync(Arg.Any<string>()).Returns((string?)null);
            _accountRepository.CreateAsync(Arg.Any<Account>()).Returns(createResponseBuilder);

            var accountResult = await _accountRegisterService.ExecuteAsync(account);

            // Assert
            Assert.NotNull(accountResult);
            Assert.Equal(account.Id,accountResult.Id);
            Assert.Equal(account.FullName,accountResult.FullName);
            Assert.Equal(account.Email,accountResult.Email);
            Assert.Equal(account.PhoneNumber,accountResult.PhoneNumber);
            Assert.Equal(account.Address,accountResult.Address);
            Assert.Equal(account.Password,accountResult.Password);
        }

        [Fact]
        public async Task RegisterAccount_WithInvalidData_ThrowsAccountRegisterException()
        {
            // Arrange
            var errors = new List<AccountErrorDto>
            {
                new("InvalidEmail", "The email provided is invalid."),
            };

            var account = _accountDataBuilder.Build();
            var createResponseBuilder = _createAccountResponseDtoDataBuilder
                                          .WithSuccess(false)
                                          .WithErrors(errors)
                                          .Build();

            // Act
            _accountRepository.GetDocumentAsync(Arg.Any<string>()).Returns((string?)null);
            _accountRepository.CreateAsync(Arg.Any<Account>()).Returns(createResponseBuilder);

             // Assert
            await Assert.ThrowsAsync<AccountRegisterException>(async () =>
                await _accountRegisterService.ExecuteAsync(account));
        }

        [Fact]
        public async Task RegisterAccount_WithExistingDocument_ThrowsExistenceDocumentException()
        {
            // Arrange
            var account = _accountDataBuilder.Build();
            _accountRepository.GetDocumentAsync(Arg.Any<string>()).Returns(account.Document.Value);

            // Act & Assert
            await Assert.ThrowsAsync<ExistenceDocumentException>(async () =>
                await _accountRegisterService.ExecuteAsync(account));
        }
    }
}
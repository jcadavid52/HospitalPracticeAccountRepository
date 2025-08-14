using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using NSubstitute;

namespace HospitalPracticeAccounts.DomainTests.ApplicationService
{
    public class AccountServiceTests
    {
        private readonly IAccountRepository _accountRepositoryMock;
        private readonly AccountService _accountService;

        public AccountServiceTests()
        {
            _accountRepositoryMock = Substitute.For<IAccountRepository>();
            _accountService = new AccountService(_accountRepositoryMock);
        }

        [Fact]
        public async Task ValidateDocumentDuplicate_ShouldThrowExistenceDocumentException_WhenDocumentExists()
        {
            //Arrange
            var document = "1545454";

            // Act
            _accountRepositoryMock.GetDocumentAsync(document).Returns(document);

            // Assert
            await Assert.ThrowsAsync<ExistenceDocumentException>(() => _accountService.ValidateDocumentDuplicate(document));
        }

        [Fact]
        public async Task ValidateDocumentDuplicate_ShouldNotThrow_WhenDocumentDoesNotExist()
        {
            // Arrange
            var document = "1545454";
            // Act
            _accountRepositoryMock.GetDocumentAsync(document).Returns((string)null!);
            // Assert
            await _accountService.ValidateDocumentDuplicate(document);
        }

        [Fact]
        public async Task AssignRoleAsync_ShouldCreateAndAssignRole_WhenRoleDoesNotExist()
        {
            // Arrange
            var accountId = Guid.NewGuid().ToString();
            var roleName = "Usuario";
            var createAccountResponseDto = 
                new IdentityResultDto { Succeeded = true, Errors = [] };

            var identityResultMock = Substitute.For<IdentityResultDto>();
            _accountRepositoryMock.RoleExistsAsync(roleName).Returns(false);
            _accountRepositoryMock.CreateRoleAsync(roleName).Returns(createAccountResponseDto);
            _accountRepositoryMock.AssignRoleAsync(accountId, roleName).Returns(createAccountResponseDto);
            // Act
            await _accountService.AssignRoleAsync(accountId, roleName);
            // Assert
            await _accountRepositoryMock.Received(1).CreateRoleAsync(roleName);
            await _accountRepositoryMock.Received(1).AssignRoleAsync(accountId, roleName);
        }

        [Fact]
        public async Task AssignRoleAsync_ShouldThrowRoleException_WhenRoleCreationFails()
        {
            // Arrange
            var accountId = Guid.NewGuid().ToString();
            var roleName = "Usuario";
            var createAccountResponseDto = 
                new IdentityResultDto { Succeeded = false, Errors = [new AccountErrorDto("Error", "No se pudo crear el rol")] };
            _accountRepositoryMock.RoleExistsAsync(roleName).Returns(false);
            _accountRepositoryMock.CreateRoleAsync(roleName).Returns(createAccountResponseDto);
            // Act & Assert
            await Assert.ThrowsAsync<RoleException>(() => _accountService.AssignRoleAsync(accountId, roleName));
        }

        [Fact]
        public async Task AssignRoleAsync_ShouldThrowNotFoundException_WhenAccountNotFound()
        {
            // Arrange
            var accountId = Guid.NewGuid().ToString();
            var roleName = "Usuario";
            var createAccountResponseDto = 
                new IdentityResultDto { Succeeded = false, Errors = [new AccountErrorDto("NotFound", "Cuenta no encontrada")] };
            _accountRepositoryMock.RoleExistsAsync(roleName).Returns(true);
            _accountRepositoryMock.AssignRoleAsync(accountId, roleName).Returns(createAccountResponseDto);
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _accountService.AssignRoleAsync(accountId, roleName));
        }

        [Fact]
        public async Task AssignRoleAsync_ShouldThrowRoleException_WhenRoleAssignmentFailsForOtherReasons()
        {
            // Arrange
            var accountId = Guid.NewGuid().ToString();
            var roleName = "Usuario";
            var createAccountResponseDto = 
                new IdentityResultDto { Succeeded = false, Errors = [new AccountErrorDto("Error", "No se pudo asignar el rol")] };
            _accountRepositoryMock.RoleExistsAsync(roleName).Returns(true);
            _accountRepositoryMock.AssignRoleAsync(accountId, roleName).Returns(createAccountResponseDto);
            // Act & Assert
            await Assert.ThrowsAsync<RoleException>(() => _accountService.AssignRoleAsync(accountId, roleName));
        }
    }
}

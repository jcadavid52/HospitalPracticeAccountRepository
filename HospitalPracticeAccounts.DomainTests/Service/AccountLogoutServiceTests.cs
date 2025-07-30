using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using NSubstitute;
using NSubstitute.ReceivedExtensions;

namespace HospitalPracticeAccounts.DomainTests.Service
{
    public class AccountLogoutServiceTests
    {
        private readonly IRefreshTokenRepository _refreshTokenRepositoryMock;
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;
        private readonly AccountLogoutService _accountLogoutService;

        public AccountLogoutServiceTests()
        {
            _refreshTokenRepositoryMock = Substitute.For<IRefreshTokenRepository>();
            _accountLogoutService = new AccountLogoutService(_refreshTokenRepositoryMock);
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
        }

        [Fact]
        public async Task LogoutService_ShouldCallRefreshTokensActive_EqualAmountRefreshTokens()
        {
            // Arrange
            var amountRefreshTokens = 7;
            var accountUserId = Guid.NewGuid().ToString();
            var refreshTokens = _refreshTokenDataBuilder.WithAccountUserId(accountUserId).Build(amountRefreshTokens);

            //Act
            _refreshTokenRepositoryMock.GetActiveByUserIdAsync(accountUserId).Returns(refreshTokens);

            await _accountLogoutService.ExecuteAsync(accountUserId);

            // Assert
            Assert.Equal(amountRefreshTokens, refreshTokens.Count());
            await _refreshTokenRepositoryMock.Received(1).GetActiveByUserIdAsync(accountUserId);
        }

        [Fact]
        public async Task LogoutService_ShouldCallUpdate_ShouldCallEqualAmountRefreshTokens()
        {
            // Arrange
            var amountRefreshTokens = 10;
            var accountUserId = Guid.NewGuid().ToString();
            var refreshTokens = _refreshTokenDataBuilder.WithAccountUserId(accountUserId).Build(amountRefreshTokens);

            //Act
            _refreshTokenRepositoryMock.GetActiveByUserIdAsync(accountUserId).Returns(refreshTokens);

            await _accountLogoutService.ExecuteAsync(accountUserId);

            //Assert
            _refreshTokenRepositoryMock.Received(refreshTokens.Count()).Update(Arg.Any<RefreshToken>());
        }
        [Fact]
        public async Task LogoutService_ShouldNotCallUpdate_ShouldCallEqualAmountToZero()
        {
            //Arrange
            var amountRefreshTokens = 0;
            var accountUserId = Guid.NewGuid().ToString();
            var refreshTokens = _refreshTokenDataBuilder.WithAccountUserId(accountUserId).Build(amountRefreshTokens);

            //Act
            _refreshTokenRepositoryMock.GetActiveByUserIdAsync(accountUserId).Returns(refreshTokens);

            await _accountLogoutService.ExecuteAsync(accountUserId);

            //Assert
            _refreshTokenRepositoryMock.Received(refreshTokens.Count()).Update(Arg.Any<RefreshToken>());
        }
    }
}
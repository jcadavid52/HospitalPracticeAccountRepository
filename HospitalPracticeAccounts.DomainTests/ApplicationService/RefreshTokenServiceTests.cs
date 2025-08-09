using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using NSubstitute;

namespace HospitalPracticeAccounts.DomainTests.ApplicationService
{
    public class RefreshTokenServiceTests
    {
        private readonly IRefreshTokenRepository _refreshTokenRepositoryMock;
        private readonly RefreshTokenService _refreshTokenService;
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;

        public RefreshTokenServiceTests()
        {
            _refreshTokenRepositoryMock = Substitute.For<IRefreshTokenRepository>();
            _refreshTokenService = new RefreshTokenService(_refreshTokenRepositoryMock);
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
        }

        [Fact]
        public void RevokeToken_WithPropertyRevoked_ShouldShowMessageException()
        {
            //Arrange
            var refreshToken = _refreshTokenDataBuilder.Build();
            var messageExceptionExpected = "Refresh token inválido o expirado";
            refreshToken.Revoke();

            //Act
            var exception = Assert.Throws<NoAuthorizeException>(() =>
            {
                _refreshTokenService.Revoke(refreshToken);
            });

            //Assert
            Assert.True(refreshToken.IsRevoked);
            Assert.Equal(messageExceptionExpected, exception.Message);
        }

        [Fact]
        public async Task GenerateAsync_ShouldCallAddAsync_ReturnsRefreshToken()
        {
            // Arrange
            var refreshToken = _refreshTokenDataBuilder.Build();

            //Act
            var refreshTokenResult = await _refreshTokenService.GenerateAsync(refreshToken.AccountUserId);

            //Assert
            await _refreshTokenRepositoryMock.Received(1).AddAsync(Arg.Any<RefreshToken>());
            Assert.False(string.IsNullOrWhiteSpace(refreshTokenResult));
        }
    }
}

using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using NSubstitute;
using System.Threading.Tasks;

namespace HospitalPracticeAccounts.DomainTests.Service
{
    public class RefreshTokenRevokeServiceTests
    {
        private readonly IRefreshTokenRepository _refreshTokenRepositoryMock;
        private readonly RefreshTokenRevokeService _refreshTokenRevokeService;
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;

        public RefreshTokenRevokeServiceTests()
        {
            _refreshTokenRepositoryMock = Substitute.For<IRefreshTokenRepository>();
            _refreshTokenRevokeService = new RefreshTokenRevokeService(_refreshTokenRepositoryMock);
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
        }

        [Fact]
        public void Execute_ShouldCallUpdate_Success()
        {
            var refreshToken = _refreshTokenDataBuilder.Build();

            _refreshTokenRepositoryMock.Update(Arg.Any<RefreshToken>());
            _refreshTokenRevokeService.Execute(refreshToken);

            _refreshTokenRepositoryMock.Received(1).Update(Arg.Any<RefreshToken>());
        }

        [Fact]
        public void Execute_WithPropertyRevoked_ShouldShowMessageException()
        {
            var refreshToken = _refreshTokenDataBuilder.Build();
            var messageExceptionExpected = "Refresh token inválido o expirado";
            refreshToken.Revoke();

            var exception = Assert.Throws<NoAuthorizeException>(() =>
            {
                _refreshTokenRevokeService.Execute(refreshToken);
            });

            Assert.True(refreshToken.IsRevoked);
            Assert.Equal(messageExceptionExpected, exception.Message);
        }
    }
}
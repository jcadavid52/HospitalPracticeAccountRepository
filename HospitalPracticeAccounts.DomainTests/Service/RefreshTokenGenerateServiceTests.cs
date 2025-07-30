using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using NSubstitute;

namespace HospitalPracticeAccounts.DomainTests.Service
{
    public class RefreshTokenGenerateServiceTests
    {
        private readonly IRefreshTokenRepository _refreshTokenRepositoryMock;
        private readonly RefreshTokenGenerateService _refreshTokenGenerateService;
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;

        public RefreshTokenGenerateServiceTests()
        {
            _refreshTokenRepositoryMock = Substitute.For<IRefreshTokenRepository>();
            _refreshTokenGenerateService = new RefreshTokenGenerateService(_refreshTokenRepositoryMock);
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
        }

        [Fact]
        public async Task AddAsync_ShouldCallAddAsync_ReturnsRefreshToken()
        {
            // Arrange
            var refreshToken = _refreshTokenDataBuilder.Build();

            //Act
            var refreshTokenResult = await _refreshTokenGenerateService.ExecuteAsync(refreshToken.AccountUserId);

            //Assert
            await _refreshTokenRepositoryMock.Received(1).AddAsync(Arg.Any<RefreshToken>());
            Assert.False(string.IsNullOrWhiteSpace(refreshTokenResult));
        }
    }
}

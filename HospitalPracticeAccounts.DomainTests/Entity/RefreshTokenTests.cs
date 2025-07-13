using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.DomainTests.Entity
{
    public class RefreshTokenTests
    {
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;

        public RefreshTokenTests()
        {
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
        }

        [Fact]
        public void RefreshToken_WithValidData_ReturnValidObject()
        {
            var token = "refreshtokentest==123*";
            var userId = "A87D84E2-B7E1-42AE-E9FA-08DDC0B442D2";

            var refreshToken = _refreshTokenDataBuilder
                .WithToken(token)
                .WithAccountUserId(userId)
                .Build();

            Assert.Equal(refreshToken.Token,token);
            Assert.Equal(refreshToken.AccountUserId,userId);
            Assert.False(refreshToken.IsRevoked);
        }

        [Theory]
        [InlineData("Token")]
        [InlineData("AccountUserId")]
        public void RefreshToken_WithEmptyProperties_ReturnsRequiredPropertyMessage(string invalidPropertie)
        {
            switch (invalidPropertie)
            {
                case "Token":
                    _refreshTokenDataBuilder.WithToken("");
                    break;
                case "AccountUserId":
                    _refreshTokenDataBuilder.WithAccountUserId("");
                    break;
            }

            var exception = Assert.Throws<PropertieRequiredException>(() =>
            {
                _refreshTokenDataBuilder.Build();
            });

            var expectedMessage = $"La propiedad '{invalidPropertie}' es requerida";
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public void RefreshToken_IsRevoked_ReturnsPropertyIsRevokedTrue()
        {
            var refreshToken = _refreshTokenDataBuilder.Build();
            refreshToken.Revoke();

            Assert.True(refreshToken.IsRevoked);
        }
    }
}
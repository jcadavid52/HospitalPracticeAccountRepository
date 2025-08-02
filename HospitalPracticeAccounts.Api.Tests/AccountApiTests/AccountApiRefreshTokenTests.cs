using Azure;
using HospitalPracticeAccounts.Domain.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalPracticeAccounts.Api.Tests.AccountApiTests
{
    public class AccountApiRefreshTokenTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly RefreshTokenDataBuilder _refreshTokenDataBuilder;
        private readonly AccountDataBuilder _accountDataBuilder;

        public AccountApiRefreshTokenTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _refreshTokenDataBuilder = new RefreshTokenDataBuilder();
            _accountDataBuilder = new AccountDataBuilder();
        }

        [Fact]
        public async Task RefreshToken_WithStatus200_ReturnsObjectRefreshTokenDto()
        {
            //Arrange
            var emailTest = "correotestrefreshtoken1@testing.com";

            var accountRegisterCommand = _accountDataBuilder
                .WithEmail(emailTest)
                .WithDocument("103768585")
                .RegisterCommandBuild();

            var accountLoginCommand = _accountDataBuilder
                .WithEmail(accountRegisterCommand.Email)
                .WithPassword(accountRegisterCommand.Password)
                .LoginCommandBuild();

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", accountRegisterCommand);

            var responseLoginApi = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/login", accountLoginCommand);

            var loginResponseDto = await responseLoginApi.Content.ReadFromJsonAsync<LoginResponseDto>();
            var refreshTokenCommand = _refreshTokenDataBuilder.WithToken(loginResponseDto!.RefreshToken).RefreshTokenCommandBuild();
            var responseRefreshTokenApi = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/refresh-token", refreshTokenCommand);

            var responseRefreshToken = await responseRefreshTokenApi.Content.ReadFromJsonAsync<RefreshTokenResponseDto>();

            //Assert
            Assert.Equal(HttpStatusCode.OK, responseRefreshTokenApi.StatusCode);
            Assert.IsType<RefreshTokenResponseDto>(responseRefreshToken);
            Assert.NotNull(responseRefreshToken);
        }

        [Fact]
        public async Task RefreshToken_WithStatus404_ReturnsObjectMessageError()
        {
            //Arrange
            var messageErrorExpected = "No se encontró entidad";
            var refreshTokenCommand = _refreshTokenDataBuilder.RefreshTokenCommandBuild();

            //Act
            var responseRefreshTokenApi = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/refresh-token", refreshTokenCommand);

            using var json = JsonDocument.Parse(await responseRefreshTokenApi.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();

            //Assert
            Assert.Equal(HttpStatusCode.NotFound, responseRefreshTokenApi.StatusCode);
            Assert.Equal(messageErrorExpected, messageResponse);
        }
    }
}
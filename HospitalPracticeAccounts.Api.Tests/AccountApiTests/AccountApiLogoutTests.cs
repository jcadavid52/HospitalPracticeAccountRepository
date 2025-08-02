using HospitalPracticeAccounts.Domain.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeAccounts.Api.Tests.AccountApiTests
{
    public class AccountApiLogoutTests: IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly AccountDataBuilder _accountDataBuilder;
        private readonly AccountSeedDatabaseMemory _accountSeedDatabaseMemory;
        public AccountApiLogoutTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _accountDataBuilder = new AccountDataBuilder();
            _accountSeedDatabaseMemory = new AccountSeedDatabaseMemory();
        }

        [Fact]
        public async Task LogoutApi_WithValidAuthorizacion_ReturnsStatus200()
        {
            //Arrange
            await _accountSeedDatabaseMemory.SeedAccountDatabase("testseeddatabase@test.com","1856663333");

            var commandLogout = _accountDataBuilder.WithId(_accountSeedDatabaseMemory.Account.Id.ToString()).LogoutCommandBuild();
            var commandLogin = _accountDataBuilder
                               .WithPassword(_accountSeedDatabaseMemory.Account.Password.Value)
                               .WithEmail(_accountSeedDatabaseMemory.Account.Email.Value)
                               .LoginCommandBuild();

            //Act
            var responseClientLogin = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/login", commandLogin);
            responseClientLogin.EnsureSuccessStatusCode();
            var loginResponseDto = await responseClientLogin.Content.ReadFromJsonAsync<LoginResponseDto>();

            ApiApp<Program>.GenerateAutorization(_client,loginResponseDto!.Token);

            var responseClientLogout = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/logout", commandLogout);
            responseClientLogout.EnsureSuccessStatusCode();

            //Assert
            Assert.Equal(HttpStatusCode.OK, responseClientLogout.StatusCode);
        }

        [Fact]
        public async Task LogoutApi_WithUnauthorized_ReturnsStatus401()
        {
            //Arrange
            await _accountSeedDatabaseMemory.SeedAccountDatabase("testseeddatabase1@test.com","44772233");

            var commandLogout = _accountDataBuilder.WithId(_accountSeedDatabaseMemory.Account.Id.ToString()).LogoutCommandBuild();

            //Act
            var responseClientLogout = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/logout", commandLogout);

            //Assert
            Assert.Equal(HttpStatusCode.Unauthorized, responseClientLogout.StatusCode);
        }
    }
}
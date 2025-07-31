using HospitalPracticeAccounts.Domain.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalPracticeAccounts.Api.Tests.AccountApiTests
{
    public class AccountApiLoginTests: IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly AccountDataBuilder _accountDataBuilder;

        public AccountApiLoginTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _accountDataBuilder = new AccountDataBuilder();
        }

        [Fact]
        public async Task LoginToDatabase_WithValidData_ReturnsLoginResponseWithStatus200()
        {
            //Arrange
            var userName = "correotest1@testing.com";
            var password = "Colombia2025*";
            var document = "45869653125";

            var commandRegister = _accountDataBuilder
                       .WithEmail(userName)
                       .WithDocument(document)
                       .WithPassword(password)
                       .RegisterCommandBuild();

            var commandLogin = _accountDataBuilder
                                .WithEmail(userName)
                                .WithPassword(password)
                                .LoginCommandBuild();

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", commandRegister);
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/login", commandLogin);
            var loginResponseDto = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            //Assert
            Assert.NotNull(loginResponseDto);
            Assert.IsType<LoginResponseDto>(loginResponseDto);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(commandLogin.User, loginResponseDto.Account.Email);
            Assert.False(string.IsNullOrEmpty(loginResponseDto.Token));
            Assert.False(string.IsNullOrEmpty(loginResponseDto.RefreshToken));
        }

        [Fact]
        public async Task LoginToDatabase_IvalidUser_ReturnErrorStatus401()
        {
            //Arrange
            var userName = "correonoexistente@testing.com";
            var password = "Colombia2025*";
            var messageExpected = "Clave o usuario inválido";

            var commandRegister = _accountDataBuilder
                                 .WithEmail("correotest2@testing.com")
                                 .WithPassword(password)
                                 .RegisterCommandBuild();

            var commandLogin = _accountDataBuilder
                               .WithPassword(password)
                               .WithEmail(userName)
                               .LoginCommandBuild();

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", commandRegister);
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/login", commandLogin);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();

            //Assert
            Assert.Equal(messageExpected, messageResponse);
            Assert.Equal(HttpStatusCode.Unauthorized,response.StatusCode);
        }
        [Fact]
        public async Task LoginToDatabase_InvalidPassword_ReturnErrorStatus401()
        {
            //Arrange
            var userName = "correotest3@testing.com";
            var password = "Colombia2025";
            var messageExpected = "Clave o usuario inválido";

            var commandRegister = _accountDataBuilder
                                 .WithEmail(userName)
                                 .RegisterCommandBuild();

            var commandLogin = _accountDataBuilder
                               .WithPassword(password)
                               .WithEmail(userName)
                               .LoginCommandBuild();

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", commandRegister);
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/login", commandLogin);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();

            //Assert
            Assert.Equal(messageExpected, messageResponse);
            Assert.Equal(HttpStatusCode.Unauthorized,response.StatusCode);
        }
    }
}
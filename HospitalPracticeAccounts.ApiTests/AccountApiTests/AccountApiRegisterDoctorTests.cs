using HospitalPracticeAccounts.Domain.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalPracticeAccounts.ApiTests.AccountApiTests
{
    public class AccountApiRegisterDoctorTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly AccountDataBuilder _accountDataBuilder;
        public AccountApiRegisterDoctorTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _accountDataBuilder = new AccountDataBuilder();

            var token = ApiApp<Program>.GenerateJwtToken();
            ApiApp<Program>.GenerateAutorization(_client, token);
        }

        [Fact]
        public async Task RegisterAccountInDatabase_WithValidData_ReturnsRegisteredAccountDtoWithStatus201()
        {
            //Arrange
            var emailTest = "correodoctortest1@testing.com";

            var command = _accountDataBuilder
                           .WithDocument("656546754")
                           .WithEmail(emailTest)
                           .RegisterCommandBuild();

            //Act
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register-doctor", command);
            var accountDto = await response.Content.ReadFromJsonAsync<AccountDto>();

            //Assert
            Assert.Equal(HttpStatusCode.Created,response.StatusCode);
            Assert.IsType<AccountDto>(accountDto);
            Assert.Equal(command.FullName, accountDto.FullName);
            Assert.Equal(command.Email, accountDto.Email);
        }

        [Fact]
        public async Task RegisterAccountInDatabase_WithExistAccount_ReturnsMessageErrorWithStatus409()
        {
            //Arrange
            var emailTest = "correodoctortest@testing.com";
            var documentTest = "103764677";
            var command = _accountDataBuilder
                          .WithEmail(emailTest)
                          .WithDocument(documentTest)
                          .RegisterCommandBuild();
            var messageResponseExpected = "No se pudo hacer el registro";
            var errorDescriptionExpected = $"Username '{emailTest}' is already taken.";

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register-doctor", command);

            command = _accountDataBuilder
                        .WithDocument("78789632")
                        .RegisterCommandBuild();

            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register-doctor", command);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();
            var errors = json.RootElement.GetProperty("errors");
            var errorDescription = errors[0].GetProperty("Description").GetString();

            //Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(messageResponseExpected, messageResponse);
            Assert.Equal(errorDescriptionExpected, errorDescription);
        }

        [Fact]
        public async Task RegisterAccountInDatabase_WithMessagePasswordNoMatch_ReturnsStatus400()
        {
            //Arrange
            var expectedMessage = "Las contraseñas no coinciden";

            var command = _accountDataBuilder
                           .WithPassword("Colombia2025*")
                           .WithConfirmPassword("Colombia2025")
                           .RegisterCommandBuild();

            //Act
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register-doctor", command);

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(expectedMessage, messageResponse);
        }
    }
}

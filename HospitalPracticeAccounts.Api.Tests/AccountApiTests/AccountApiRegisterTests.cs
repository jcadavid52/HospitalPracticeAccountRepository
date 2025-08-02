using HospitalPracticeAccounts.Domain.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalPracticeAccounts.Api.Tests.AccountApiTests
{
    public class AccountApiRegisterTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly AccountDataBuilder _accountDataBuilder;
        public AccountApiRegisterTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _accountDataBuilder = new AccountDataBuilder();
        }

        [Fact]
        public async Task RegisterAccountInDatabase_WithValidData_ReturnsRegisteredAccountDtoWithStatus201()
        {
            //Arrange
            var command = _accountDataBuilder
                           .WithDocument("888885525")
                           .RegisterCommandBuild();

            //Act
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", command);
            var accountDto = await response.Content.ReadFromJsonAsync<AccountDto>();

            //Assert
            Assert.Equal(HttpStatusCode.Created,response.StatusCode);
            Assert.IsType<AccountDto>(accountDto);
            Assert.Equal(command.FullName, accountDto.FullName);
            Assert.Equal(command.Email, accountDto.Email);
            Assert.Equal(command.PhoneNumber, accountDto.PhoneNumber);
            Assert.Equal(command.Age, accountDto.Age);
            Assert.Equal(command.Address, accountDto.Address);
        }

        [Fact]
        public async Task RegisterAccountInDatabase_WithExistAccount_ReturnsMessageErrorWithStatus409()
        {
            //Arrange
            var emailTest = "correotest@testing.com";
            var documentTest = "103764677";
            var command = _accountDataBuilder
                          .WithEmail(emailTest)
                          .WithDocument(documentTest)
                          .RegisterCommandBuild();
            var messageResponseExpected = "No se pudo hacer el registro";
            var errorDescriptionExpected = $"Username '{emailTest}' is already taken.";

            //Act
            await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", command);

            command = _accountDataBuilder
                        .WithDocument("78789632")
                        .RegisterCommandBuild();

            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", command);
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
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.AccountApiPath}/register", command);

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = json.RootElement.GetProperty("message").GetString();

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(expectedMessage, messageResponse);
        }
    }
}

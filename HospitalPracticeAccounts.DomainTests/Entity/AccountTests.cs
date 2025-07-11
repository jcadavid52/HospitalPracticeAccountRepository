using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.DomainTests.Entity
{
    public class AccountTests
    {
        private readonly AccountDataBuilder _accountDataBuilder;
        public AccountTests()
        {
           _accountDataBuilder = new AccountDataBuilder(); 
        }

        [Fact]
        public void CreateAccount_ValidData_ReturnsValidObject()
        {
            var fullName = "Nombre válido";
            var email = "email@test.com";
            var phoneNumber = "3001234567";
            var address = "Dirección válida";
            var age = 30;
            var password = "Colombia123*";
            var confirmPassword = "Colombia123*";

            var account = _accountDataBuilder
                            .WithFullName(fullName)
                            .WithEmail(email)
                            .WithPhoneNumber(phoneNumber)
                            .WithAddress(address)
                            .WithAge(age)
                            .WithPassword(password)
                            .WithConfirmPassword(confirmPassword)
                            .Build();

            Assert.Equal(account.FullName,fullName);
            Assert.Equal(account.Email,email);
            Assert.Equal(account.PhoneNumber,phoneNumber);
            Assert.Equal(account.Address,address);
            Assert.Equal(account.Age,age);
            Assert.Equal(account.Password,password);
            Assert.Equal(account.ConfirmPassword,confirmPassword);
        }

        [Theory]
        [InlineData("FullName")]
        [InlineData("Email")]
        [InlineData("PhoneNumber")]
        [InlineData("Address")]
        [InlineData("Password")]
        [InlineData("ConfirmPassword")]
        public void CreateAccount_WithEmptyProperty_ReturnsRequiredPropertyMessage(string invalidPropertie)
        {
            switch (invalidPropertie)
            {
                case "FullName":
                    _accountDataBuilder.WithFullName("");
                    break;
                case "Email":
                    _accountDataBuilder.WithEmail("");
                    break;
                case "PhoneNumber":
                    _accountDataBuilder.WithPhoneNumber("");
                    break;
                case "Address":
                    _accountDataBuilder.WithAddress("");
                    break;
                case "Password":
                    _accountDataBuilder.WithPassword("");
                    break;
                case "ConfirmPassword":
                    _accountDataBuilder.WithConfirmPassword("");
                    break;
            }

            var exception = Assert.Throws<PropertieRequiredException>(() =>
            {
                _accountDataBuilder.Build();
            });

            var expectedMessage = $"La propiedad '{invalidPropertie}' es requerida";
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("FullName", (int)AccountPropertiesConfig.FullNameMinLength, (int)AccountPropertiesConfig.FullNameMaxLength)]
        [InlineData("Email", (int)AccountPropertiesConfig.EmailMinLength, (int)AccountPropertiesConfig.EmailMaxLength)]
        [InlineData("PhoneNumber", (int)AccountPropertiesConfig.PhoneNumberMinLength, (int)AccountPropertiesConfig.PhoneNumberMaxLength)]
        [InlineData("Address", (int)AccountPropertiesConfig.AddressMinLength, (int)AccountPropertiesConfig.AddressMaxLength)]
        [InlineData("Password", (int)AccountPropertiesConfig.PasswordMinLength, (int)AccountPropertiesConfig.PasswordMaxLength)]
        public void CreateAccount_WithMinAndMaxLengthProperty_ReturnsCharacterLengthValidationMessage(string invalidPropertie, int MinimumLengthPropertie, int MaximumLengthPropertie)
        {
            var accountMaxLengthBuild = new AccountDataBuilder();
            var accountMinLengthBuild = new AccountDataBuilder();

            switch (invalidPropertie)
            {
                case "FullName":
                    accountMinLengthBuild.WithFullName("C");
                    accountMaxLengthBuild.WithFullName("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;
                case "Email":
                    accountMinLengthBuild.WithEmail("emai");
                    accountMaxLengthBuild.WithEmail("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;
                case "PhoneNumber":
                    accountMinLengthBuild.WithPhoneNumber("123456");
                    accountMaxLengthBuild.WithPhoneNumber("12345678910");
                    break;
                case "Address":
                    accountMinLengthBuild.WithAddress("add");
                    accountMaxLengthBuild.WithAddress("Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras lacus urna, consequat ut mauris at.");
                    break;
                case "Password":
                    accountMinLengthBuild.WithPassword("Pass12*");
                    accountMaxLengthBuild.WithPassword("AQAAAAIAAYagAAAAEFH3xrbKU2KsU3lsxE9Pk6pQyYYTq4Uku2LXdEgiOmubJGuLiCoPWFMPhr9DenUSHw==AQAAAAIAAYagAAAAEFH3xrbKU2KsU3lsxE9Pk6pQyYYTq4Uku2LXdEgiOmubJGuLiCoPWFMPhr9DenUSHw==");
                    break;
            }

            var exceptionMinLength = Assert.Throws<PropertieLengthException>(() =>
            {
                accountMinLengthBuild.Build();
            });
            var exceptionMaxLength = Assert.Throws<PropertieLengthException>(() =>
            {
                accountMaxLengthBuild.Build();
            });

            var expectedMessage = $"La propiedad '{invalidPropertie}' debe tener entre {MinimumLengthPropertie} y {MaximumLengthPropertie} caracteres";
            Assert.Equal(expectedMessage, exceptionMinLength.Message);
            Assert.Equal(expectedMessage, exceptionMaxLength.Message);
        }

        [Theory]
        [InlineData("Password", "contraseña inválida")]
        [InlineData("Email", "correo inválido")]
        [InlineData("PhoneNumber", "teléfono inválido")]
        public void CreateAccount_WithInvalidProperty_ReturnsInvalidPropertyMessage(string invalidPropertie, string expectedMessage)
        {
            switch (invalidPropertie)
            {
                case "Email":
                    _accountDataBuilder.WithEmail("correoinvalido.com");
                    break;
                case "PhoneNumber":
                    _accountDataBuilder.WithPhoneNumber("3127u189x");
                    break;
                case "Password":
                    _accountDataBuilder.WithPassword("Colombia");
                    break;
            }

            var exception = Assert.Throws<RegularExpressionsException>(() =>
            {
                _accountDataBuilder.Build();
            });

            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(120)]
        public void CreateAccount_WithAgeOutsideValidRange_ReturnsValidAgeRangeMessage(int invalidAge)
        {
            var exception = Assert.Throws<PropertieLengthException>(() =>
            {
                _accountDataBuilder.WithAge(invalidAge).Build();
            });

            var expectedMessage = $"La propiedad 'Age' debe tener entre {(int)AccountPropertiesConfig.AgeMinimum} y {(int)AccountPropertiesConfig.AgeMaximum}";
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public void CreateAccount_WithMismatchedPasswords_ReturnsPasswordsDoNotMatchMessage()
        {
            var exception = Assert.Throws<ConfirmPasswordException>(() =>
            {
                _accountDataBuilder.WithConfirmPassword("Colombia123").Build();
            });

            var expectedMessage = "Las contraseñas no coinciden";
            Assert.Equal(expectedMessage, exception.Message);
        }
    }
}
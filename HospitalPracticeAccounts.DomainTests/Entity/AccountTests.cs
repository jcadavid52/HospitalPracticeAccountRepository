using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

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
            //Arrange
            var fullName = "Nombre válido";
            var document = "14589633";
            var documentType = "CC";
            var email = "email@test.com";
            var phoneNumber = "3001234567";
            var address = "Dirección válida";
            var age = 30;
            var password = "Colombia123*";
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-age));

            var account = _accountDataBuilder
                            .WithFullName(fullName)
                            .WithDocument(document)
                            .WithDocumentType(documentType)
                            .WithEmail(email)
                            .WithPhoneNumber(phoneNumber)
                            .WithAddress(address)
                            .WithBirthDate(birthDate)
                            .WithPassword(password)
                            .Build();

            //Act & Assert

            Assert.Equal(account.FullName.Value,fullName);
            Assert.Equal(account.Document.Value,document);
            Assert.Equal(account.Email.Value,email);
            Assert.Equal(account.PhoneNumber.Value,phoneNumber);
            Assert.Equal(account.Address.Value,address);
            Assert.Equal(account.Age.Value,age);
            Assert.Equal(account.Birthdate.Value,birthDate);
            Assert.Equal(account.Password.Value,password);
            Assert.Equal(account.DocumentType.Value,documentType);
        }

        [Theory]
        [InlineData("FullName")]
        [InlineData("Document")]
        [InlineData("Email")]
        [InlineData("PhoneNumber")]
        [InlineData("Address")]
        [InlineData("Password")]
        public void CreateAccount_WithEmptyProperty_ReturnsRequiredPropertyMessage(string invalidPropertie)
        {
            // Arrange
            switch (invalidPropertie)
            {
                case "FullName":
                    _accountDataBuilder.WithFullName("");
                    break;
                case "Document":
                    _accountDataBuilder.WithDocument("");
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
            }

            //Act

            var exception = Assert.Throws<PropertieRequiredException>(() =>
            {
                _accountDataBuilder.Build();
            });

            var expectedMessage = $"La propiedad '{invalidPropertie}' es requerida";

            // Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("FullName", (int)AccountPropertiesConfig.FullNameMinLength, (int)AccountPropertiesConfig.FullNameMaxLength)]
        [InlineData("Document", (int)AccountPropertiesConfig.DocumentMinLength, (int)AccountPropertiesConfig.DocumentMaxLength)]
        [InlineData("Email", (int)AccountPropertiesConfig.EmailMinLength, (int)AccountPropertiesConfig.EmailMaxLength)]
        [InlineData("PhoneNumber", (int)AccountPropertiesConfig.PhoneNumberMinLength, (int)AccountPropertiesConfig.PhoneNumberMaxLength)]
        [InlineData("Address", (int)AccountPropertiesConfig.AddressMinLength, (int)AccountPropertiesConfig.AddressMaxLength)]
        [InlineData("Password", (int)AccountPropertiesConfig.PasswordMinLength, (int)AccountPropertiesConfig.PasswordMaxLength)]
        public void CreateAccount_WithMinAndMaxLengthProperty_ReturnsCharacterLengthValidationMessage(string invalidPropertie, int MinimumLengthPropertie, int MaximumLengthPropertie)
        {
            // Arrange
            var accountMaxLengthBuild = new AccountDataBuilder();
            var accountMinLengthBuild = new AccountDataBuilder();

            switch (invalidPropertie)
            {
                case "FullName":
                    accountMinLengthBuild.WithFullName("C");
                    accountMaxLengthBuild.WithFullName("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;
                case "Document":
                    accountMinLengthBuild.WithDocument("123");
                    accountMaxLengthBuild.WithDocument("1234567890123456");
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

            //Act
            var exceptionMinLength = Assert.Throws<PropertieLengthException>(() =>
            {
                accountMinLengthBuild.Build();
            });
            var exceptionMaxLength = Assert.Throws<PropertieLengthException>(() =>
            {
                accountMaxLengthBuild.Build();
            });

            var expectedMessage = $"La propiedad '{invalidPropertie}' debe tener entre {MinimumLengthPropertie} y {MaximumLengthPropertie} caracteres";

            // Assert
            Assert.Equal(expectedMessage, exceptionMinLength.Message);
            Assert.Equal(expectedMessage, exceptionMaxLength.Message);
        }

        [Theory]
        [InlineData("Password", "contraseña inválida")]
        [InlineData("Document", "documento inválido")]
        [InlineData("Email", "correo inválido")]
        [InlineData("PhoneNumber", "teléfono inválido")]
        public void CreateAccount_WithInvalidProperty_ReturnsInvalidPropertyMessage(string invalidPropertie, string expectedMessage)
        {
            //Arrange
            switch (invalidPropertie)
            {
                case "Email":
                    _accountDataBuilder.WithEmail("correoinvalido.com");
                    break;
                case "Document":
                    _accountDataBuilder.WithDocument("1256587h");
                    break;
                case "PhoneNumber":
                    _accountDataBuilder.WithPhoneNumber("3127u189x");
                    break;
                case "Password":
                    _accountDataBuilder.WithPassword("Colombia");
                    break;
            }

            //Act
            var exception = Assert.Throws<RegularExpressionsException>(() =>
            {
                _accountDataBuilder.Build();
            });

            //Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public void CreateAccount_WithAgeOutsideMinimal_ReturnsValidAgeRangeMessage()
        {
            //Arrange & Act
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow);

            var exception = Assert.Throws<PropertieLengthException>(() =>
            {
                _accountDataBuilder.WithBirthDate(birthDate).Build();
            });

            var expectedMessage = $"La propiedad 'Age' debe tener entre {(int)AccountPropertiesConfig.AgeMinimum} y {(int)AccountPropertiesConfig.AgeMaximum}";

            //Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public void CreateAccount_WithAgeOutsideMaximumReturnsValidAgeRangeMessage()
        {
            //Arrange
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-(int)AccountPropertiesConfig.AgeMaximum - 1));

            //Act
            var exception = Assert.Throws<PropertieLengthException>(() =>
            {
                _accountDataBuilder.WithBirthDate(birthDate).Build();
            });

            var expectedMessage = $"La propiedad 'Age' debe tener entre {(int)AccountPropertiesConfig.AgeMinimum} y {(int)AccountPropertiesConfig.AgeMaximum}";

            //Assert
            Assert.Equal(expectedMessage, exception.Message);
        }
    }
}
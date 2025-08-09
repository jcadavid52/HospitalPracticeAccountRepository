using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Login;
using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Logout;
using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.Api.Tests
{
    public class AccountDataBuilder
    {
        private Guid _id = Guid.NewGuid();
        private string _fullName = "Name Test";
        private string _document = "144852554";
        private string _documentType = DocumentType.Cedula.Value;
        private string _email = "emailtest@test.com";
        private DateOnly _birthDate = new DateOnly(1993, 1, 1);
        private string _phoneNumber = "3129980909";
        private string _address = "calle 20 valida";
        private int _age = 30;
        private string _password = "Colombia2025*";
        private string _confirmPassword = "Colombia2025*";

        public AccountDataBuilder WithId(string id)
        {
            _id = Guid.Parse(id);
            return this;
        }

        public AccountDataBuilder WithFullName(string fullName)
        {
            _fullName = fullName;
            return this;
        }

        public AccountDataBuilder WithDocument(string document)
        {
            _document = document;
            return this;
        }

        public AccountDataBuilder WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public AccountDataBuilder WithAddress(string address)
        {
            _address = address;
            return this;
        }

        public AccountDataBuilder WithAge(int age)
        {
            _age = age;
            return this;
        }

        public AccountDataBuilder WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public AccountDataBuilder WithConfirmPassword(string confirmPassword)
        {
            _confirmPassword = confirmPassword;
            return this;
        }

        public AccountDataBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public RegisterCommand RegisterCommandBuild()
        {
            return new RegisterCommand(_fullName,_email,_phoneNumber,_document,_documentType,_birthDate,_address,_password,_confirmPassword);
        }

        public LoginCommand LoginCommandBuild()
        {
            return new LoginCommand(_email, _password);
        }

        public LogoutCommand LogoutCommandBuild()
        {
            return new LogoutCommand(_id.ToString());
        }

        public Account Build()
        {
            return new Account
            {
                Id = _id,
                FullName = new FullName(_fullName),
                Document = new Document(_document),
                DocumentType = DocumentType.From(_documentType),
                Email = new Email(_email),
                Birthdate = new BirthDate(_birthDate),
                PhoneNumber = new PhoneNumber(_phoneNumber),
                Address = new Address(_address),
                Age = new Age(_age),
                Password = new Password(_password),
            };
        }
    }
}
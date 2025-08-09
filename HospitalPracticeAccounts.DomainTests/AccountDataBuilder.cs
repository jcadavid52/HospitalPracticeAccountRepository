using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.DomainTests
{
    public class AccountDataBuilder
    {
        private string _fullName = "Name Test";
        private string _document = "14565869";
        private string _documentType = DocumentType.Cedula.Value;
        private string _email = "emailtest@test.com";
        private DateOnly _birthDate = new(1993, 1, 1);
        private string _phoneNumber = "3129980909";
        private string _address = "calle 20 valida";
        private int _age = 30;
        private string _password = "Colombia2025*";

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

        public AccountDataBuilder WithDocumentType(string documentType)
        {
            _documentType = documentType;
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

        public AccountDataBuilder WithBirthDate(DateOnly birthDate)
        {
            _birthDate = birthDate;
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

        public AccountDataBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public Account Build()
        {
            return new Account
            {
                Id = Guid.NewGuid(),
                FullName = new FullName(_fullName),
                Document = new Document(_document),
                DocumentType = DocumentType.From(_documentType),
                Email = new Email(_email),
                Birthdate = new BirthDate(_birthDate),
                PhoneNumber = new PhoneNumber(_phoneNumber),
                Address = new Address(_address),
                Age = new Age(new BirthDate(_birthDate).GetAge()),
                Password = new Password(_password),
            };
        }
    }
}
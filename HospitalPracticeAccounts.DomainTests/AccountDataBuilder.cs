using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects;

namespace HospitalPracticeAccounts.DomainTests
{
    public class AccountDataBuilder
    {
        private string _fullName = "Name Test";
        private string _document = "14565869";
        private string _email = "emailtest@test.com";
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
                Email = new Email(_email),
                PhoneNumber = new PhoneNumber(_phoneNumber),
                Address = new Address(_address),
                Age = new Age(_age),
                Password = new Password(_password),
            };
        }

        public IEnumerable<Account>  Build(int? count = 10)
        {
            var accounts = new List<Account>();

            for (int i = 0; i < count; i++)
            {
                var account = new Account
                {
                    Id = Guid.NewGuid(),
                    FullName = new FullName($"testdata{i}" + _fullName),
                    Document = new Document($"{i+1}" + _document),
                    Email = new Email($"testdata{i}" + _email),
                    PhoneNumber = new PhoneNumber(_phoneNumber),
                    Address = new Address($"testdata{i}" + _address),
                    Age = new Age(_age + 20 + i),
                    Password = new Password($"testdata{i}" + _password)
                };

                accounts.Add(account);
            }

            return accounts;
        }
    }
}
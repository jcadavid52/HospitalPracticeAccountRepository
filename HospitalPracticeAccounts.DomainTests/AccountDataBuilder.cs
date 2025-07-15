using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.DomainTests
{
    public class AccountDataBuilder
    {
        private string _fullName = "Name Test";
        private string _email = "emailtest@test.com";
        private string _phoneNumber = "3129980909";
        private string _address = "calle 20 valida";
        private int _age = 30;
        private string _password = "Colombia2025*";
        private string _confirmPassword = "Colombia2025*";

        public AccountDataBuilder WithFullName(string fullName)
        {
            _fullName = fullName;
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

        public Account Build()
        {
            return new Account
            {
                Id = Guid.NewGuid(),
                FullName = _fullName,
                Email = _email,
                PhoneNumber = _phoneNumber,
                Address = _address,
                Age = _age,
                Password = _password,
                ConfirmPassword = _confirmPassword,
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
                    FullName = $"testdata{i}" + _fullName,
                    Email = $"testdata{i}" + _email,
                    PhoneNumber = _phoneNumber,
                    Address = $"testdata{i}" + _address,
                    Age = _age + 20 + i,
                    Password = $"testdata{i}" + _password,
                    ConfirmPassword = $"testdata{i}" + _confirmPassword,
                };

                accounts.Add(account);
            }

            return accounts;
        }
    }
}
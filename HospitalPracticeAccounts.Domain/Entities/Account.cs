using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class Account : DomainEntity
    {
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _address = string.Empty;
        private int _age = 0;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public required string FullName
        {
            get => _fullName;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrWhiteSpace(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(FullName)}' es requerida");

                if (trimmedValue.Length > (int)AccountPropertiesConfig.FullNameMaxLength || trimmedValue.Length < (int)AccountPropertiesConfig.FullNameMinLength)
                    throw new PropertieLengthException($"La propiedad '{nameof(FullName)}' debe tener entre {(int)AccountPropertiesConfig.FullNameMinLength} y {(int)AccountPropertiesConfig.FullNameMaxLength} caracteres");

                _fullName = trimmedValue;
            }
        }

        public required string Email
        {
            get => _email;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrWhiteSpace(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(Email)}' es requerida");

                if (trimmedValue.Length > (int)AccountPropertiesConfig.EmailMaxLength || trimmedValue.Length < (int)AccountPropertiesConfig.EmailMinLength)
                    throw new PropertieLengthException($"La propiedad '{nameof(Email)}' debe tener entre {(int)AccountPropertiesConfig.EmailMinLength} y {(int)AccountPropertiesConfig.EmailMaxLength} caracteres");

                if (!IsValidEmail(trimmedValue))
                    throw new RegularExpressionsException("correo inválido");

                _email = trimmedValue;
            }
        }

        public required string PhoneNumber
        {
            get => _phoneNumber;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrWhiteSpace(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(PhoneNumber)}' es requerida");

                if (trimmedValue.Length > (int)AccountPropertiesConfig.PhoneNumberMaxLength || trimmedValue.Length < (int)AccountPropertiesConfig.PhoneNumberMinLength)
                    throw new PropertieLengthException($"La propiedad '{nameof(PhoneNumber)}' debe tener entre {(int)AccountPropertiesConfig.PhoneNumberMinLength} y {(int)AccountPropertiesConfig.PhoneNumberMaxLength} caracteres");

                if (!IsValidPhoneNumber(trimmedValue))
                    throw new RegularExpressionsException("teléfono inválido");

                _phoneNumber = trimmedValue;
            }
        }

        public required string Address
        {
            get => _address;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrWhiteSpace(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(Address)}' es requerida");

                if (trimmedValue.Length > (int)AccountPropertiesConfig.AddressMaxLength || trimmedValue.Length < (int)AccountPropertiesConfig.AddressMinLength)
                    throw new PropertieLengthException($"La propiedad '{nameof(Address)}' debe tener entre {(int)AccountPropertiesConfig.AddressMinLength} y {(int)AccountPropertiesConfig.AddressMaxLength} caracteres");

                _address = trimmedValue;
            }
        }

        public required int Age
        {
            get => _age;
            init
            {
                if (value > (int)AccountPropertiesConfig.AgeMaximum || value < (int)AccountPropertiesConfig.AgeMinimum)
                    throw new PropertieLengthException($"La propiedad '{nameof(Age)}' debe tener entre {(int)AccountPropertiesConfig.AgeMinimum} y {(int)AccountPropertiesConfig.AgeMaximum}");

                _age = value;
            }
        }

        public bool IsActive { get; private set; } = true;

        public required string Password
        {
            get => _password;
            init
            {
                if (string.IsNullOrEmpty(value))
                    throw new PropertieRequiredException($"La propiedad '{nameof(Password)}' es requerida");

                if (!IsValidPassword(value))
                    throw new RegularExpressionsException("contraseña inválida");

                if (value.Length > (int)AccountPropertiesConfig.PasswordMaxLength || value.Length < (int)AccountPropertiesConfig.PasswordMinLength)
                    throw new PropertieLengthException($"La propiedad '{nameof(Password)}' debe tener entre {(int)AccountPropertiesConfig.PasswordMinLength} y {(int)AccountPropertiesConfig.PasswordMaxLength} caracteres");

                _password = value;
            }
        }

        public required string ConfirmPassword
        {
            get => _confirmPassword;
            init
            {
                if (string.IsNullOrEmpty(value))
                    throw new PropertieRequiredException($"La propiedad '{nameof(ConfirmPassword)}' es requerida");

                if (value != Password)
                    throw new ConfirmPasswordException("Las contraseñas no coinciden");

                _confirmPassword = value;
            }
        }

        public void Deactivate() => IsActive = false;
        private static bool IsValidPassword(string password) => Regex.IsMatch(password, AccountRegularExpressions.Password);
        private static bool IsValidEmail(string email) => Regex.IsMatch(email, AccountRegularExpressions.Email);
        private static bool IsValidPhoneNumber(string phoneNumber) => Regex.IsMatch(phoneNumber, AccountRegularExpressions.PhoneNumber);
    }
}

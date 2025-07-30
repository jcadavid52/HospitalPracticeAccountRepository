using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class Account : DomainEntity
    {
        public required FullName FullName { get; init; }

        public required Email Email { get; init; }

        public required PhoneNumber PhoneNumber { get; init; }

        public required Address Address { get; init; }

        public required Age Age { get; init; }

        public required Password Password { get; init; }

        public bool IsActive { get; private set; } = true;

        //public required string ConfirmPassword
        //{
        //    get => _confirmPassword;
        //    init
        //    {
        //        if (string.IsNullOrEmpty(value))
        //            throw new PropertieRequiredException($"La propiedad '{nameof(ConfirmPassword)}' es requerida");

        //        if (value != Password.Value)
        //            throw new ConfirmPasswordException("Las contraseñas no coinciden");

        //        _confirmPassword = value;
        //    }
        //}

        public void Deactivate() => IsActive = false;
    }
}
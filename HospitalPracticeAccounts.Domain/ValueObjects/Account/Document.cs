using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class Document
    {
        public string Value { get; } = default!;

        public Document(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Document)}' es requerida");

            if (value.Length > (int)AccountPropertiesConfig.DocumentMaxLength || value.Length < (int)AccountPropertiesConfig.DocumentMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Document)}' debe tener entre {(int)AccountPropertiesConfig.DocumentMinLength} y {(int)AccountPropertiesConfig.DocumentMaxLength} caracteres");

            if (!IsValidDocument(value))
                throw new RegularExpressionsException("documento inválido");

            Value = value;
        }

        private static bool IsValidDocument(string document) => Regex.IsMatch(document, AccountRegularExpressions.Document);

        public override bool Equals(object obj) => obj is Document other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}

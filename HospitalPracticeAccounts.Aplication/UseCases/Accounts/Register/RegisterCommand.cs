using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;
using System.Text.Json.Serialization;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register
{
    public record RegisterCommand(
        string FullName,
        string Email,
        string Document,
        string DocumentType,
        string Password,
        string ConfirmPassword
        ) : IRequest<AccountDto>
    {
        [JsonIgnore]
        public string Role { get; init; } = string.Empty;
    }
}

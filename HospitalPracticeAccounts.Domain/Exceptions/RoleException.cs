using HospitalPracticeAccounts.Domain.Dtos;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class RoleException(string message, IEnumerable<AccountErrorDto> errors) : Exception(message)
    {
        public IEnumerable<AccountErrorDto> Errors { get; } = errors;
    }
}

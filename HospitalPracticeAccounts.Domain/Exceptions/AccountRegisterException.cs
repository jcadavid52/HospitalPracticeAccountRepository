using HospitalPracticeAccounts.Domain.Dtos;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public sealed class AccountRegisterException:Exception
    {
        public IEnumerable<AccountErrorDto> Errors { get; } = [];

        public AccountRegisterException(string message, IEnumerable<AccountErrorDto> errors) : base(message)
        {
            Errors = errors;
        }
    }
}
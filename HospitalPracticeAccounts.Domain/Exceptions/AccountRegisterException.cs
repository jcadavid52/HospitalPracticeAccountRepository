using HospitalPracticeAccounts.Domain.Dtos;
using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class AccountRegisterException:Exception
    {
        public IEnumerable<AccountErrorDto> Errors { get; } = new List<AccountErrorDto>();

        [ExcludeFromCodeCoverage]
        public AccountRegisterException()
        {
        }
        [ExcludeFromCodeCoverage]
        public AccountRegisterException(string message) : base(message)
        {

        }
        public AccountRegisterException(string message, IEnumerable<AccountErrorDto> errors) : base(message)
        {
            Errors = errors;
        }

        [ExcludeFromCodeCoverage]
        public AccountRegisterException(string message, Exception inner) : base(message, inner)
        {
        }

    }
}
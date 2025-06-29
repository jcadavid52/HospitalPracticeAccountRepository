using HospitalPracticeAccounts.Domain.Dtos;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class AccountRegisterException:Exception
    {
        public IEnumerable<AccountErrorDto> Errors { get; } = new List<AccountErrorDto>();
        public AccountRegisterException()
        {

        }
        public AccountRegisterException(string message) : base(message)
        {

        }
        public AccountRegisterException(string message, IEnumerable<AccountErrorDto> errors) : base(message)
        {
            Errors = errors;
        }

        public AccountRegisterException(string message, Exception inner) : base(message, inner)
        {
        }

    }
}

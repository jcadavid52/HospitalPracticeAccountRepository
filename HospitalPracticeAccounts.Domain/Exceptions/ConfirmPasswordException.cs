using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class ConfirmPasswordException:Exception
    {
        [ExcludeFromCodeCoverage]
        public ConfirmPasswordException()
        {

        }
        public ConfirmPasswordException(string message) : base(message)
        {
        }

        [ExcludeFromCodeCoverage]
        public ConfirmPasswordException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
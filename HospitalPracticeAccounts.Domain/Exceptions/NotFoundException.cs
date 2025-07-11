using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class NotFoundException:Exception
    {
        [ExcludeFromCodeCoverage]
        public NotFoundException()
        {

        }
        public NotFoundException(string message) : base(message)
        {
        }

        [ExcludeFromCodeCoverage]
        public NotFoundException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

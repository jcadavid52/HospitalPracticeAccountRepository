using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieRequiredException:Exception
    {
        [ExcludeFromCodeCoverage]
        public PropertieRequiredException()
        {

        }
        public PropertieRequiredException(string message) : base(message)
        {
        }

        [ExcludeFromCodeCoverage]
        public PropertieRequiredException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
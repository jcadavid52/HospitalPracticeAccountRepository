namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieRequiredException:Exception
    {
        public PropertieRequiredException()
        {

        }
        public PropertieRequiredException(string message) : base(message)
        {
        }

        public PropertieRequiredException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

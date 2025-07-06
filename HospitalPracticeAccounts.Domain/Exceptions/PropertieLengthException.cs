namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieLengthException:Exception
    {
        public PropertieLengthException()
        {

        }
        public PropertieLengthException(string message) : base(message)
        {
        }

        public PropertieLengthException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

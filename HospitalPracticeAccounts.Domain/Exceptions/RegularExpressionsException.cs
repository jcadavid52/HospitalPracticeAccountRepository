namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class RegularExpressionsException:Exception
    {
        public RegularExpressionsException()
        {

        }
        public RegularExpressionsException(string message) : base(message)
        {
        }

        public RegularExpressionsException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

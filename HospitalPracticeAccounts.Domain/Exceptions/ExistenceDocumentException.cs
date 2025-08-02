namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class ExistenceDocumentException: Exception
    {
        public ExistenceDocumentException(string message) : base(message)
        {
        }
    }
}

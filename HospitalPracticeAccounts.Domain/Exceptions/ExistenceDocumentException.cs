namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public sealed class ExistenceDocumentException(string message) : Exception(message)
    {
    }
}

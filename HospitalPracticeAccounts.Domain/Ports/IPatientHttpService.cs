namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IPatientHttpService
    {
        Task<bool> ValidateExistenceAsync(string document, string documentType, string email);
    }
}

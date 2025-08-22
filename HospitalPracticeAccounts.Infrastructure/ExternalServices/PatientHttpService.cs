using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Infrastructure.ExternalServices
{
    public class PatientHttpService : IPatientHttpService
    {
        public Task<bool> ValidateExistenceAsync(string document, string documentType, string email)
        {
            throw new NotImplementedException();
        }
    }
}

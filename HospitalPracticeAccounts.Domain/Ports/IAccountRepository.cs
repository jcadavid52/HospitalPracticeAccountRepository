using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(string id);

        Task<Account?> GetByUsernameAsync(string userName);

        Task<string?> GetDocumentAsync(string document);

        Task<CreateAccountResponseDto> CreateAsync(Account account);

        Task<Account?> LoginAsync(string userName, string password);
    }
}

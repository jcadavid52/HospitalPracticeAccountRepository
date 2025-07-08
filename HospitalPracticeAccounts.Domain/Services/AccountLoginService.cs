using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountLoginService(IAccountRepository accountRepository)
    {
        public async Task<Account> ExecuteAsync(string username, string password)
        {
            var loginResult = await accountRepository.LoginAsync(username,password);
            return loginResult;
        }
    }
}
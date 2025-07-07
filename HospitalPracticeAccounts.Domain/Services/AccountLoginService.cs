using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountLoginService
    {
        private readonly IAccountRepository _accountRepository;
        public AccountLoginService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }
        public async Task<Account> ExecuteAsync(string username, string password)
        {
            var loginResult = await _accountRepository.LoginAsync(username,password);
            return loginResult;
        }
    }
}

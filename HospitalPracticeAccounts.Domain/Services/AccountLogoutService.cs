using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountLogoutService(IRefreshTokenRepository refreshTokenRepository)
    {
        public async Task ExecuteAsync(string accountUserId)
        {
            var refreshTokens = await refreshTokenRepository.GetActiveByUserIdAsync(accountUserId);

            foreach(var refreshToken in refreshTokens)
            {
                refreshToken.Revoke();
                refreshTokenRepository.Update(refreshToken);
            }
        }
    }
}
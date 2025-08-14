using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    [Repository]
    public class RefreshTokenRepository(DataContext context) : GenericRepository<RefreshToken>(context),IRefreshTokenRepository
    {
        public async Task<List<RefreshToken>> GetActiveByUserIdAsync(string accountUserId)
        {
              return await Query().Where(
                refreshToken => refreshToken.AccountUserId == accountUserId
                && refreshToken.ExpiresAt > DateTime.UtcNow
                && !refreshToken.IsRevoked).ToListAsync();
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await Query().FirstOrDefaultAsync(rt => rt.Token == token);
        }
    }
}

using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token);

        Task<IEnumerable<RefreshToken>> GetActiveByUserId(string accountUserId);

        Task AddAsync(RefreshToken refreshToken);

        void Update(RefreshToken refreshToken);
    }
}

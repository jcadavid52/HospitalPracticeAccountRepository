using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.Ports;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    [Repository]
    public class RefreshTokenRepository(IGenericRepository<RefreshToken> genericRepository) : IRefreshTokenRepository
    {
        public async Task<RefreshToken?> GetByTokenAsync(string token) => await genericRepository.GetByPropertyNameAsync("Token",token) ?? throw new NotFoundException("No se encontró entidad");

        public async Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(string accountUserId) => await genericRepository.GetAllAsync(filter: refreshToken => refreshToken.AccountUserId == accountUserId && refreshToken.ExpiresAt > DateTime.UtcNow && !refreshToken.IsRevoked);

        public async Task AddAsync(RefreshToken refreshToken) => await genericRepository.AddAsync(refreshToken);

        public void Update(RefreshToken refreshToken) => genericRepository.Update(refreshToken);
    }
}
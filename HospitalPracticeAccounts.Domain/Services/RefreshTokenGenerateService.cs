using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using System.Security.Cryptography;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class RefreshTokenGenerateService(IRefreshTokenRepository refreshTokenRepository)
    {
        public async Task<string> ExecuteAsync(string userId)
        {
            var refreshTokenString = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshToken = new RefreshToken()
            {
                Token = refreshTokenString,
                AccountUserId = userId
            };

            await refreshTokenRepository.AddAsync(refreshToken);

            return refreshTokenString;
        }
    }
}
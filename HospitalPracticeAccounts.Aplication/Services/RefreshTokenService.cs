using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using System.Security.Cryptography;

namespace HospitalPracticeAccounts.Aplication.Services
{
    [ApplicationService]
    public class RefreshTokenService(IRefreshTokenRepository refreshTokenRepository)
    {
        public async Task<string> GenerateAsync(string userId)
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

        public void Revoke(RefreshToken refreshToken)
        {
            if (refreshToken!.IsRevoked || refreshToken.IsExpired())
                throw new NoAuthorizeException("Refresh token inválido o expirado");

            refreshToken.Revoke();
        }
    }
}
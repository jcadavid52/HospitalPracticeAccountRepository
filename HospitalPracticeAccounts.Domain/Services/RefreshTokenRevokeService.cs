using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class RefreshTokenRevokeService(IRefreshTokenRepository refreshTokenRepository)
    {
        public void Execute(RefreshToken refreshToken)
        {
            if (refreshToken!.IsRevoked || refreshToken.IsExpired())
                throw new NoAuthorizeException("Refresh token inválido o expirado");

            refreshToken.Revoke();
            refreshTokenRepository.Update(refreshToken);
        }
    }   
}
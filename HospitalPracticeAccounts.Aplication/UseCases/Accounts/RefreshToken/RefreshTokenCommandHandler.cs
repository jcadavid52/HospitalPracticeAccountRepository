using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.RefreshToken
{
    public class RefreshTokenCommandHandler(
        RefreshTokenService refreshTokenService,
        IJwtProvider jwtProvider,
        IAccountRepository accountRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RefreshTokenCommand,RefreshTokenResponseDto>
    {
        public async Task<RefreshTokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await refreshTokenRepository.GetByTokenAsync(request.RefreshToken) ?? throw new NotFoundException("No se encontró entidad");
            refreshTokenService.Revoke(existingToken);

            var account = await accountRepository.GetByIdAsync(existingToken.AccountUserId) ?? throw new NotFoundException("No se encontró entidad");
            var roles = accountRepository.GetRolesByUserAsync(account.Id.ToString());
            var accessToken = jwtProvider.GenerateToken(account,roles);
            var refreshToken = await refreshTokenService.GenerateAsync(account.Id.ToString());

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new RefreshTokenResponseDto(accessToken, refreshToken);
        }
    }
}
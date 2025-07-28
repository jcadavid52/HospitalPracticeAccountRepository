using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.RefreshTokens.Commands
{
    public class RefreshTokenCommandHandler(RefreshTokenRevokeService refreshTokenRevokeService,RefreshTokenGenerateService refreshTokenGenerateService, IJwtProvider jwtProvider, IAccountRepository accountRepository, IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, RefreshTokenResponseDto>
    {
        public async Task<RefreshTokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await refreshTokenRepository.GetByTokenAsync(request.RefreshToken);
            refreshTokenRevokeService.Execute(existingToken!);

            var account = await accountRepository.GetByIdAsync(existingToken!.AccountUserId);
            var accessToken = jwtProvider.GenerateToken(account);
            var refreshToken = await refreshTokenGenerateService.ExecuteAsync(account.Id.ToString());

            await unitOfWork.SaveChangesAsync();

            return new RefreshTokenResponseDto(accessToken, refreshToken);
        }
    }
}
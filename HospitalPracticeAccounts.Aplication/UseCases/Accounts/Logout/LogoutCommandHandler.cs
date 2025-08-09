using HospitalPracticeAccounts.Domain.Ports;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Logout
{
    public class LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand>
    {
        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var refreshTokens = await refreshTokenRepository.GetActiveByUserIdAsync(request.AccountUserId);

            foreach (var refreshToken in refreshTokens)
            {
                refreshToken.Revoke();
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
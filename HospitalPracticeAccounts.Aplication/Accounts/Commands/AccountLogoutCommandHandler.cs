using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public class AccountLogoutCommandHandler(AccountLogoutService accountLogoutService,IUnitOfWork unitOfWork) : IRequestHandler<AccountLogoutCommand>
    {
        public async Task Handle(AccountLogoutCommand request, CancellationToken cancellationToken)
        {
            await accountLogoutService.ExecuteAsync(request.AccountUserId);

            await unitOfWork.SaveChangesAsync();
        }
    }
}
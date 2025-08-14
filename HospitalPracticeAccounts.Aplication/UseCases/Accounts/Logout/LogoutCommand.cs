using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Logout
{
    public record LogoutCommand(string AccountUserId):IRequest;
}

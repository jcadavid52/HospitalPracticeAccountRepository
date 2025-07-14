using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public record AccountLogoutCommand(string AccountUserId):IRequest;
}

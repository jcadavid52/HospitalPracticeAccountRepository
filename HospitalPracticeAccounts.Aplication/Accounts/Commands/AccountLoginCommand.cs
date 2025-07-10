using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public record AccountLoginCommand(string User,string Password):IRequest<LoginResponseDto>;
}

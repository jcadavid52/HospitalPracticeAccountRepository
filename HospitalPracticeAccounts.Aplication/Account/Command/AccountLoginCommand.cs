using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Account.Command
{
    public record AccountLoginCommand(string User,string Password):IRequest<LoginResponseDto>;
}

using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public record RefreshTokenCommand(string RefreshToken):IRequest<RefreshTokenResponseDto>;
}
using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.RefreshTokens.Commands
{
    public record RefreshTokenCommand(string RefreshToken):IRequest<RefreshTokenResponseDto>;
}
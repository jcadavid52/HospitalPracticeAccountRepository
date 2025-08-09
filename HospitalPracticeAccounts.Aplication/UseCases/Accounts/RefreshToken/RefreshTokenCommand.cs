using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.RefreshToken
{
    public record RefreshTokenCommand(string RefreshToken):IRequest<RefreshTokenResponseDto>;
}
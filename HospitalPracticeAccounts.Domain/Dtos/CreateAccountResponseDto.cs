namespace HospitalPracticeAccounts.Domain.Dtos
{
    public class CreateAccountResponseDto
    {
        public bool Succeeded { get; init; }

        public IEnumerable<AccountErrorDto> Errors { get; init; } = [];

        public static CreateAccountResponseDto Success() => new CreateAccountResponseDto { Succeeded = true };

        public static CreateAccountResponseDto Failure(IEnumerable<AccountErrorDto> errors)
        {
            return new CreateAccountResponseDto { Succeeded = false, Errors = errors };
        }
    }
}

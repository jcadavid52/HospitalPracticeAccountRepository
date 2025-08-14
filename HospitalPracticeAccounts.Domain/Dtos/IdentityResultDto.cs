namespace HospitalPracticeAccounts.Domain.Dtos
{
    public class IdentityResultDto
    {
        public bool Succeeded { get; init; }

        public IEnumerable<AccountErrorDto> Errors { get; init; } = [];

        public static IdentityResultDto Success() => new IdentityResultDto { Succeeded = true };

        public static IdentityResultDto Failure(IEnumerable<AccountErrorDto> errors)
        {
            return new IdentityResultDto { Succeeded = false, Errors = errors };
        }
    }
}

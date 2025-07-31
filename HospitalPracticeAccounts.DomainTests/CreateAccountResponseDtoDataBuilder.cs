using HospitalPracticeAccounts.Domain.Dtos;

namespace HospitalPracticeAccounts.DomainTests
{
    public class CreateAccountResponseDtoDataBuilder
    {
        private bool _success = true;
        private IEnumerable<AccountErrorDto> _errors = [];

        public CreateAccountResponseDtoDataBuilder WithSuccess(bool success)
        {
            _success = success;
            return this;
        }

        public CreateAccountResponseDtoDataBuilder WithErrors(IEnumerable<AccountErrorDto> errors)
        {
            _errors = errors ?? [];
            return this;
        }

        public CreateAccountResponseDto Build()
        {
            return new CreateAccountResponseDto()
            {
                Succeeded = _success,
                Errors = _errors
            };
        }
    }
}

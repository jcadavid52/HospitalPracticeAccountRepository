using HospitalPracticeAccounts.Aplication.UseCases.Accounts.RefreshToken;

namespace HospitalPracticeAccounts.ApiTests
{
    public class RefreshTokenDataBuilder
    {
        private string _token = "refreshtoken==123*";

        public RefreshTokenDataBuilder WithToken(string token)
        {
            _token = token;
            return this;
        }

        public RefreshTokenCommand RefreshTokenCommandBuild()
        {
            return new RefreshTokenCommand(_token);
        }
    }
}
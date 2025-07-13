using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.DomainTests
{
    public class RefreshTokenDataBuilder
    {
        private string _token = "refreshtoken==123*";
        private string _userId = "4C5A4C20-8443-424F-EF20-08DDC00C03F9";

        public RefreshTokenDataBuilder WithToken(string token)
        {
            _token = token;
            return this;
        }

        public RefreshTokenDataBuilder WithAccountUserId(string userId)
        {
            _userId = userId;
            return this;
        }

        public RefreshToken Build()
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = _token,
                AccountUserId = _userId
            };
        }
    }
}

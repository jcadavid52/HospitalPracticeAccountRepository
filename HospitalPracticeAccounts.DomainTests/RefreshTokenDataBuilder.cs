using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.DomainTests
{
    public class RefreshTokenDataBuilder
    {
        private string _token = "refreshtoken==123*";
        private string _userId = Guid.NewGuid().ToString();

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

        public IEnumerable<RefreshToken> Build(int? count = 10)
        {
            var refreshTokens = new List<RefreshToken>();

            for (int i = 0; i < count; i++)
            {
                var refreshToken = new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    Token = $"testdata{i}" + _token,
                    AccountUserId = _userId
                };

                refreshTokens.Add(refreshToken);
            }

            return refreshTokens;
        }
    }
}

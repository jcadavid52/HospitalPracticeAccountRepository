using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalPracticeAccounts.Infrastructure.DataSource
{
    public class RefreshTokenModelConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(refreshToken => refreshToken.Id);

            builder.Property(refreshToken => refreshToken.Token).IsRequired();
            builder.Property(refreshToken => refreshToken.AccountUserId).IsRequired();

            builder.HasOne<ApplicationAccount>()
                .WithMany()
                .HasForeignKey(refreshToken => refreshToken.AccountUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

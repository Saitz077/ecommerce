using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entities.Config
{
    public class IdentityRoleConfig : IEntityTypeConfiguration<IdentityRole<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityRole<int>> builder)
        {
            builder.HasData(
                new IdentityRole<int>
                {
                    Id = 1,
                    Name = "User",
                    NormalizedName = "USER"
                },
                new IdentityRole<int>
                {
                    Id = 2,
                    Name = "Editor",
                    NormalizedName = "EDITOR"
                },
                new IdentityRole<int>
                {
                    Id = 3,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                }
            );
        }
    }
}

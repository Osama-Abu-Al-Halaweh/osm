using Laqeetha.Web.DataAccess.Seed;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

// Identity roles table (AspNetRoles): seeds the two roles.
public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.HasData(ReferenceData.Roles);
    }
}

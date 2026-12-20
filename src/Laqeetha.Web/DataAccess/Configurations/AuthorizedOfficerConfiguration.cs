using Laqeetha.Web.DataAccess.Seed;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class AuthorizedOfficerConfiguration : IEntityTypeConfiguration<AuthorizedOfficer>
{
    public void Configure(EntityTypeBuilder<AuthorizedOfficer> builder)
    {
        builder.HasKey(a => a.AuthorizedOfficerId);

        builder.Property(a => a.EmployeeNumber).HasMaxLength(20).IsRequired();
        builder.Property(a => a.IsRegistered).HasDefaultValue(false);

        // EmployeeNumber is unique; it is also the key that User.EmployeeNumber points to.
        builder.HasAlternateKey(a => a.EmployeeNumber)
            .HasName("UQ_AuthorizedOfficer_EmployeeNumber");

        // Sample authorized Employee Numbers (written into the migration).
        builder.HasData(ReferenceData.AuthorizedOfficers);
    }
}

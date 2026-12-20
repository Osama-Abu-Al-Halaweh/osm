using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

// Extra columns and rules of the Identity user table (AspNetUsers).
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(50).IsRequired();
        builder.Property(u => u.StudentId).HasMaxLength(20);
        builder.Property(u => u.EmployeeNumber).HasMaxLength(20);

        // A user is a student (StudentId) or an officer (EmployeeNumber), never both, never neither.
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_User_StudentOrOfficer",
            "([StudentId] IS NOT NULL AND [EmployeeNumber] IS NULL) OR ([StudentId] IS NULL AND [EmployeeNumber] IS NOT NULL)"));

        // Unique only among the rows that have a value.
        builder.HasIndex(u => u.StudentId, "UX_User_StudentId")
            .IsUnique()
            .HasFilter("[StudentId] IS NOT NULL");

        builder.HasIndex(u => u.EmployeeNumber, "UX_User_EmployeeNumber")
            .IsUnique()
            .HasFilter("[EmployeeNumber] IS NOT NULL");

        // An officer's EmployeeNumber must exist in AuthorizedOfficers.
        builder.HasOne(u => u.AuthorizedOfficer)
            .WithOne(a => a.User)
            .HasForeignKey<User>(u => u.EmployeeNumber)
            .HasPrincipalKey<AuthorizedOfficer>(a => a.EmployeeNumber)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

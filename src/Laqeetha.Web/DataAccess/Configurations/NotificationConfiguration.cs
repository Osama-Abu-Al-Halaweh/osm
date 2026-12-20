using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.NotificationId);

        builder.Property(n => n.Type).HasMaxLength(20).IsRequired();
        builder.Property(n => n.IsRead).HasDefaultValue(false);
        builder.Property(n => n.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Notification_Type",
            "[Type] IN ('ClaimApproved', 'ClaimRejected', 'ClaimClosed')"));

        // One notification per claim.
        builder.HasIndex(n => n.ClaimId, "UX_Notification_ClaimId").IsUnique();

        // Notification list of a user, newest first, with the read flag in the index.
        builder.HasIndex(n => new { n.RecipientId, n.CreatedAt }, "IX_Notification_Recipient_CreatedAt")
            .IsDescending(false, true)
            .IncludeProperties(n => n.IsRead);

        builder.HasOne(n => n.Recipient)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.RecipientId)
            .OnDelete(DeleteBehavior.NoAction);

        // The recipient must be the owner of the claim: (ClaimId, RecipientId) -> Claim (ClaimId, ClaimantId).
        builder.HasOne(n => n.Claim)
            .WithMany()
            .HasForeignKey(n => new { n.ClaimId, n.RecipientId })
            .HasPrincipalKey(c => new { c.ClaimId, c.ClaimantId })
            .HasConstraintName("FK_Notification_ClaimOwner")
            .OnDelete(DeleteBehavior.NoAction);
    }
}

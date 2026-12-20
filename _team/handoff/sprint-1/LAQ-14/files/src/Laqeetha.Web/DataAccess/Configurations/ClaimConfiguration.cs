using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.HasKey(c => c.ClaimId);

        builder.Property(c => c.ProofDetails).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.Status).HasMaxLength(20).IsRequired().HasDefaultValue(ClaimStatus.Pending);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Claim_Status", "[Status] IN ('Pending', 'Approved', 'Rejected', 'Closed')");
            t.HasCheckConstraint("CK_Claim_ProofNotBlank", "LTRIM(RTRIM([ProofDetails])) <> ''");
            // Pending/Closed claims have no reviewer; Approved/Rejected claims always have one.
            t.HasCheckConstraint(
                "CK_Claim_Review",
                "([Status] IN ('Pending', 'Closed') AND [ReviewedById] IS NULL AND [ReviewedAt] IS NULL) " +
                "OR ([Status] IN ('Approved', 'Rejected') AND [ReviewedById] IS NOT NULL AND [ReviewedAt] IS NOT NULL)");
        });

        // A student can have only one pending claim on the same item.
        builder.HasIndex(c => new { c.FoundItemId, c.ClaimantId }, "UX_Claim_OnePendingPerStudentItem")
            .IsUnique()
            .HasFilter("[Status] = 'Pending'");

        // An item can have only one approved claim.
        builder.HasIndex(c => c.FoundItemId, "UX_Claim_OneApprovedPerItem")
            .IsUnique()
            .HasFilter("[Status] = 'Approved'");

        // (ClaimId, ClaimantId) is unique so Notification can point to the claim AND its owner.
        builder.HasAlternateKey(c => new { c.ClaimId, c.ClaimantId })
            .HasName("UQ_Claim_ClaimId_ClaimantId");

        builder.HasIndex(c => c.FoundItemId, "IX_Claim_FoundItemId");
        builder.HasIndex(c => c.ClaimantId, "IX_Claim_ClaimantId");

        builder.HasOne(c => c.FoundItem)
            .WithMany(f => f.Claims)
            .HasForeignKey(c => c.FoundItemId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.Claimant)
            .WithMany(u => u.Claims)
            .HasForeignKey(c => c.ClaimantId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.ReviewedBy)
            .WithMany(u => u.ReviewedClaims)
            .HasForeignKey(c => c.ReviewedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

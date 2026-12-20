using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class HandoverConfiguration : IEntityTypeConfiguration<Handover>
{
    public void Configure(EntityTypeBuilder<Handover> builder)
    {
        builder.HasKey(h => h.HandoverId);

        builder.Property(h => h.HandoverAt).HasDefaultValueSql("SYSUTCDATETIME()");

        // One handover per claim.
        builder.HasIndex(h => h.ClaimId, "UX_Handover_ClaimId").IsUnique();

        builder.HasOne(h => h.Claim)
            .WithOne(c => c.Handover)
            .HasForeignKey<Handover>(h => h.ClaimId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(h => h.Officer)
            .WithMany(u => u.Handovers)
            .HasForeignKey(h => h.OfficerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

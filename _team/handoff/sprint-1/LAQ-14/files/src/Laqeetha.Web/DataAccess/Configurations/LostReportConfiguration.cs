using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class LostReportConfiguration : IEntityTypeConfiguration<LostReport>
{
    public void Configure(EntityTypeBuilder<LostReport> builder)
    {
        builder.HasKey(r => r.LostReportId);

        builder.Property(r => r.ItemName).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(1000).IsRequired();
        builder.Property(r => r.Location).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Status).HasMaxLength(20).IsRequired().HasDefaultValue(LostReportStatus.Open);
        builder.Property(r => r.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_LostReport_Status", "[Status] IN ('Open', 'Resolved')");
            t.HasCheckConstraint(
                "CK_LostReport_NotBlank",
                "LTRIM(RTRIM([ItemName])) <> '' AND LTRIM(RTRIM([Description])) <> '' AND LTRIM(RTRIM([Location])) <> ''");
        });

        builder.HasIndex(r => r.OwnerId, "IX_LostReport_OwnerId");

        builder.HasOne(r => r.Owner)
            .WithMany(u => u.LostReports)
            .HasForeignKey(r => r.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

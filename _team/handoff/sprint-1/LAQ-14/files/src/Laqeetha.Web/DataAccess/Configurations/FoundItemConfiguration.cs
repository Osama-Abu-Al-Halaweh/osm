using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laqeetha.Web.DataAccess.Configurations;

public class FoundItemConfiguration : IEntityTypeConfiguration<FoundItem>
{
    public void Configure(EntityTypeBuilder<FoundItem> builder)
    {
        builder.HasKey(f => f.FoundItemId);

        builder.Property(f => f.ItemName).HasMaxLength(100).IsRequired();
        builder.Property(f => f.Description).HasMaxLength(1000).IsRequired();
        builder.Property(f => f.Location).HasMaxLength(100).IsRequired();
        builder.Property(f => f.Status).HasMaxLength(20).IsRequired().HasDefaultValue(FoundItemStatus.Available);
        builder.Property(f => f.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_FoundItem_Status", "[Status] IN ('Available', 'Reserved', 'Returned')");
            t.HasCheckConstraint(
                "CK_FoundItem_NotBlank",
                "LTRIM(RTRIM([ItemName])) <> '' AND LTRIM(RTRIM([Description])) <> '' AND LTRIM(RTRIM([Location])) <> ''");
        });

        // Used by the browse/search page (filter by status, order by date).
        builder.HasIndex(f => new { f.Status, f.DateFound }, "IX_FoundItem_Status_DateFound");
    }
}

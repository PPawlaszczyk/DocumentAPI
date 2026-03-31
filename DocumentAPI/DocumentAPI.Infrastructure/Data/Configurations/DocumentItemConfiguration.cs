using DocumentAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentAPI.Infrastructure.Persistence.Configurations;

public class DocumentItemConfiguration : IEntityTypeConfiguration<DocumentItem>
{
    public void Configure(EntityTypeBuilder<DocumentItem> builder)
    {
        builder.HasKey(di => di.Id);

        builder.Property(di => di.ArticleName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(di => di.TaxRate)
            .HasPrecision(5, 2);

        builder.Property(di => di.NetValue)
            .HasPrecision(18, 2);
    }
}

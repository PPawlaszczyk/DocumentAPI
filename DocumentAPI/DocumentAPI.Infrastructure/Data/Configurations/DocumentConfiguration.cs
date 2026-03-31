using DocumentAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentAPI.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.DescriptiveNo)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.Kind)
            .IsRequired();

        builder.Property(d => d.RowVersion)
            .IsConcurrencyToken();

        builder.HasMany(d => d.Items)
            .WithOne()
            .HasForeignKey("DocumentId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(d => d.Items).AutoInclude();
    }
}

using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>Maps <see cref="UploadedProduct"/> to the <c>uploaded_products</c> table, shared by every user.</summary>
internal sealed class UploadedProductConfiguration : IEntityTypeConfiguration<UploadedProduct>
{
    /// <summary>Sets the key, column sizes and the indexes for listing by category and by owner.</summary>
    /// <param name="builder">Configures the UploadedProduct entity.</param>
    public void Configure(EntityTypeBuilder<UploadedProduct> builder)
    {
        builder.ToTable(Constants.Persistence.Tables.UploadedProducts);
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.OwnerId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(p => p.Name).HasMaxLength(Domain.Constants.Products.MaxNameLength);
        builder.Property(p => p.Category).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.Property(p => p.Shape).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.Property(p => p.Color).HasConversion(c => c.Value, v => HexColor.Parse(v)).HasMaxLength(Domain.Constants.Colors.Length);
        builder.Property(p => p.Material).HasMaxLength(Domain.Constants.Products.MaxMaterialLength);
        builder.Property(p => p.Notes).HasMaxLength(Domain.Constants.Products.MaxNotesLength);
        builder.Property(p => p.ImageKey).HasMaxLength(Constants.Persistence.StorageKeyLength);
        builder.Property(p => p.SourceKey).HasMaxLength(Constants.Persistence.StorageKeyLength).HasDefaultValue("");
        builder.Property(p => p.SelectionWidth).HasDefaultValue(1d);
        builder.Property(p => p.SelectionHeight).HasDefaultValue(1d);
        builder.Ignore(p => p.Selection);
        builder.HasIndex(p => new { p.Category, p.Name });
        builder.HasIndex(p => p.OwnerId);
    }
}

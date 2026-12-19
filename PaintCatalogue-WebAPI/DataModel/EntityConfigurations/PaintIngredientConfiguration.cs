using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaintCatalogue_WebAPI.DataModel.Entities;

namespace PaintCatalogue_WebAPI.DataModel.EntityConfigurations;

public class PaintIngredientConfiguration : IEntityTypeConfiguration<PaintIngredient>
{
    public void Configure(EntityTypeBuilder<PaintIngredient> builder)
    {
        builder.ToTable("PaintIngredients");

        builder.HasKey(pi => new { pi.PaintId, pi.PigmentId });

        builder.HasOne(pi => pi.Paint)
            .WithMany(p => p.PaintIngredients)
            .HasForeignKey(pi => pi.PaintId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pi => pi.Pigment)
            .WithMany(p => p.PaintIngredients)
            .HasForeignKey(pi => pi.PigmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(pi => pi.PaintId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = 1");

        builder.HasData(new PaintIngredient
        {
            PaintId = 1,
            PigmentId = 1,
            IsPrimary = true
        }, new PaintIngredient
        {
            PaintId = 2,
            PigmentId = 2,
            IsPrimary = true
        });
    }
}
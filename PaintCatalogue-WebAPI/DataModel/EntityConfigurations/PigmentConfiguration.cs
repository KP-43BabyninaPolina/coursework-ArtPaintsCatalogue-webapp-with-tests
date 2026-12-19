using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaintCatalogue_WebAPI.DataModel.Entities;

namespace PaintCatalogue_WebAPI.DataModel.EntityConfigurations;

public class PigmentConfiguration : IEntityTypeConfiguration<Pigment>
{
    public void Configure(EntityTypeBuilder<Pigment> builder)
    {
        builder.ToTable("Pigments");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(6);

        builder.HasIndex(p => p.Code)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.IsNatural)
            .IsRequired();

        builder.HasData(new Pigment
        {
            Id = 1,
            Code = "PB29",
            Name = "Ultramarine Blue",
            IsNatural = false
        }, new Pigment
        {
            Id = 2,
            Code = "PR108",
            Name = "Cadmium Red",
            IsNatural = false
        }, new Pigment
        {
            Id = 3,
            Code = "PY35",
            Name = "Cadmium Yellow",
            IsNatural = false
        }, new Pigment
        {
            Id = 4,
            Code = "PB28",
            Name = "Cobalt Blue",
            IsNatural = false
        }, new Pigment
        {
            Id = 5,
            Code = "PBr7",
            Name = "Burnt Sienna",
            IsNatural = true
        }, new Pigment
        {
            Id = 6,
            Code = "PY43",
            Name = "Yellow Ochre",
            IsNatural = true
        }, new Pigment
        {
            Id = 7,
            Code = "PG18",
            Name = "Viridian Green",
            IsNatural = false
        });
    }
}
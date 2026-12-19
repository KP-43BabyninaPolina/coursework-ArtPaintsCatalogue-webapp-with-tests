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
            Code = "NBr901",
            Name = "Selenium Natural Brown",
            IsNatural = true
        }, new Pigment
        {
            Id = 3,
            Code = "PB902",
            Name = "Selenium Synthetic Blue",
            IsNatural = false
        }, new Pigment
        {
            Id = 4,
            Code = "NBr903",
            Name = "Selenium Natural Umber",
            IsNatural = true
        }, new Pigment
        {
            Id = 5,
            Code = "PB904",
            Name = "Selenium Synthetic Red",
            IsNatural = false
        }, new Pigment
        {
            Id = 6,
            Code = "NBr905",
            Name = "Selenium Natural Ochre",
            IsNatural = true
        }, new Pigment
        {
            Id = 7,
            Code = "PY906",
            Name = "Selenium Synthetic Yellow",
            IsNatural = false
        });
    }
}
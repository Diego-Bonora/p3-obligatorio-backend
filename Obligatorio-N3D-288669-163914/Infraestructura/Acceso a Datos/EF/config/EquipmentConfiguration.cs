using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.OwnsOne(e => e.Brand, VOBrand => VOBrand.Property(x => x.Value).HasColumnName("Brand"));
        builder.OwnsOne(e => e.Model, VOModel => VOModel.Property(x => x.Value).HasColumnName("Model"));
        builder.OwnsOne(e => e.Stock, VOStock => VOStock.Property(x => x.Value).HasColumnName("Stock"));

        builder.UseTphMappingStrategy();
    }
}
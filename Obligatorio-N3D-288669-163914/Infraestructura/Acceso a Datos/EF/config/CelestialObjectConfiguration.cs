using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class CelestialObjectConfiguration : IEntityTypeConfiguration<CelestialObject>
{
    public void Configure(EntityTypeBuilder<CelestialObject> builder)
    {
        builder.ToTable("CelestialObjects");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.OwnsOne(c => c.Name, VOName => VOName.Property(x => x.Value).HasColumnName("Name"));
        builder.OwnsOne(c => c.Type, VOType => VOType.Property(x => x.Value).HasColumnName("Type"));
        builder.OwnsOne(c => c.ApparentMagnitude, VOApparentMagnitude => VOApparentMagnitude.Property(x => x.Value).HasColumnName("ApparentMagnitude"));
    }
}

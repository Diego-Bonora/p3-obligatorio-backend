using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class EyepieceConfiguration : IEntityTypeConfiguration<Eyepiece>
{
    public void Configure(EntityTypeBuilder<Eyepiece> builder)
    {
        builder.OwnsOne(e => e.Diameter, VODiameter => VODiameter.Property(x => x.Value).HasColumnName("Diameter"));
        builder.OwnsOne(e => e.ViewingAngle,
            VOViewingAngle => VOViewingAngle.Property(x => x.Value).HasColumnName("ViewingAngle"));
    }
}
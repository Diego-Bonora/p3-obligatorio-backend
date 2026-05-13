using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class MountConfiguration : IEntityTypeConfiguration<Mount>

{
    public void Configure(EntityTypeBuilder<Mount> builder)
    {
        builder.OwnsOne(m => m.Payload, VOPayload => VOPayload.Property(x => x.Value).HasColumnName("Payload"));
        builder.Property(m => m.Computerized).HasColumnName("Computerized");
        builder.HasOne(m => m.FrameType).WithMany().HasForeignKey("FrameTypeId");
    }
}
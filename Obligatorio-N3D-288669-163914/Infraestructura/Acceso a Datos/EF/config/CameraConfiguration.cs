using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class CameraConfiguration : IEntityTypeConfiguration<Camera>
{
    public void Configure(EntityTypeBuilder<Camera> builder)
    {
        builder.OwnsOne(c => c.Resolution,
            VOResolution => VOResolution.Property(x => x.Value).HasColumnName("Resolution"));
        builder.OwnsOne(c => c.PixelSize, VOPixelSize => VOPixelSize.Property(x => x.Value).HasColumnName("PixelSize"));
        builder.HasOne(c => c.SensorType).WithMany().HasForeignKey("SensorTypeId");
    }
}
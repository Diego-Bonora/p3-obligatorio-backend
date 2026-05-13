using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class FrameTypeConfiguration : IEntityTypeConfiguration<FrameType>
{
    public void Configure(EntityTypeBuilder<FrameType> builder)
    {
        builder.ToTable("FrameTypes");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedOnAdd();
        builder.HasDiscriminator<string>("Discriminator")
            .HasValue<Equatorial>("Equatorial")                                                                                                                      
            .HasValue<Hybrid>("Hybrid")
            .HasValue<Alt_azimuth>("Alt_azimuth");   
    }
}
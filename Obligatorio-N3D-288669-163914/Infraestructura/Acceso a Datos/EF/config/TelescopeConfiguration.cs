using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class TelescopeConfiguration : IEntityTypeConfiguration<Telescope>
{
    public void Configure(EntityTypeBuilder<Telescope> builder)
    {
        builder.OwnsOne(t => t.Opening, VOOpening => VOOpening.Property(x => x.Value).HasColumnName("Opening"));
        builder.OwnsOne(t => t.FocalRatio,
            VOFocalRatio => VOFocalRatio.Property(x => x.Value).HasColumnName("FocalRatio"));
        builder.OwnsOne(t => t.FocalDistance,
            VOFocalDistance => VOFocalDistance.Property(x => x.Value).HasColumnName("FocalDistance"));
        builder.OwnsOne(t => t.Weight, VOWeight => VOWeight.Property(x => x.Value).HasColumnName("Weight"));
    }
}
using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class AuditConfiguration : IEntityTypeConfiguration<Audit>
{
    public void Configure(EntityTypeBuilder<Audit> builder)
    {
        builder.ToTable("Audits");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedOnAdd();
        builder.Property(a => a.EntityId).HasColumnName("EntityId");                                                                                                                                                                     
        builder.Property(a => a.EntityType).HasColumnName("EntityType");  
        builder.OwnsOne(a => a.Date, VODate => VODate.Property(x => x.Value).HasColumnName("Date"));
        builder.Property(a => a.Action).HasColumnName("Action");
        builder.Property(a => a.User).HasColumnName("User");
    }
}
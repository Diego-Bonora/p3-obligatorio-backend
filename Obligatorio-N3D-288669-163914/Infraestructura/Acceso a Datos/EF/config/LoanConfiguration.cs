using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedOnAdd();

        builder.OwnsOne(l => l.StartDate, VODate => VODate.Property(x => x.Value).HasColumnName("StartDate"));
        builder.OwnsOne(l => l.EndDate, VODate => VODate.Property(x => x.Value).HasColumnName("EndDate"));

        builder.HasOne(l => l.Member).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(l => l.Telescope).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(l => l.Mount).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(l => l.Camera).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(l => l.Eyepiece).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(l => l.Status).WithMany().OnDelete(DeleteBehavior.NoAction);
    }
}

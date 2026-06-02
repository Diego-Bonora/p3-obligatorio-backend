using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedOnAdd();

        builder.OwnsOne(b => b.ObservationDate, v => v.Property(x => x.Value).HasColumnName("ObservationDate"));

        builder.Property(b => b.AIIndicator).HasMaxLength(50).IsRequired();
        builder.Property(b => b.AIDetail).HasMaxLength(300).IsRequired();

        builder.HasOne(b => b.Loan).WithMany().OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(b => b.CelestialObject).WithMany().OnDelete(DeleteBehavior.NoAction);
    }
}

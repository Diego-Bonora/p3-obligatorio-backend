using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Acceso_a_Datos.EF.config;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedOnAdd();

        builder.OwnsOne(u => u.Name, VOName => VOName.Property(x => x.Value).HasColumnName("Name"));
        builder.OwnsOne(u => u.LastName, VOLastName => VOLastName.Property(x => x.Value).HasColumnName("LastName"));
        builder.OwnsOne(u => u.Phone, VOPhone => VOPhone.Property(x => x.Value).HasColumnName("Phone"));
        builder.OwnsOne(u => u.Email, VOEmail => VOEmail.Property(x => x.Value).HasColumnName("Email"));
        builder.OwnsOne(u => u.Password, VOPassword => VOPassword.Property(x => x.Value).HasColumnName("Password"));
        builder.OwnsOne(u => u.Username, VOUsername => VOUsername.Property(x => x.Value).HasColumnName("Username"));
        builder.HasDiscriminator<string>("Discriminator")                                                                                                                    
            .HasValue<Administrator>("Administrator")                                                                                                                        
            .HasValue<Coordinator>("Coordinator")
            .HasValue<Member>("Member");                                                                                                                                     

    }
}
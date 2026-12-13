using IrregularVerbs.Domain.Usuario;
using IrregularVerbs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    public class UsuarioEntityConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> entityConfiguration)
        {
            entityConfiguration.ToTable("Usuarios");

            entityConfiguration.Ignore(u => u.Events);
            entityConfiguration.Ignore(u => u.NombreCompleto);

            entityConfiguration.Property(u => u.Id).HasColumnName("idUsuario").IsRequired(true);
            entityConfiguration.Property(u => u.UserName).HasColumnName("Username").HasMaxLength(255).IsRequired(true);
            entityConfiguration.Property(u => u.Email).HasColumnName("email").HasMaxLength(500).IsRequired(true);
            // Fecha local (DateTime.Now), sin zona horaria.
            entityConfiguration.Property(u => u.CreationDate)
                .HasColumnType(ConfiguracionPostgreSql.TipoFechaSinZona)
                .HasConversion<ConversorFechaSinZona>()
                .IsRequired(true);
            entityConfiguration.Property(u => u.Nombre).HasMaxLength(200).IsRequired(false);
            entityConfiguration.Property(u => u.Apellidos).HasMaxLength(500).IsRequired(false);
            // Las cuentas existentes siguen entrando: la migración las deja activas.
            entityConfiguration.Property(u => u.Activa).HasDefaultValue(true).IsRequired(true);
            

           
        }
    }
}

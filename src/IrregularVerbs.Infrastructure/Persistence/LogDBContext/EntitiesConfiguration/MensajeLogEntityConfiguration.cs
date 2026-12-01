using IrregularVerbs.Domain.MensajesLog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IrregularVerbs.Infrastructure.Persistence.LogDBContext.EntitiesConfiguration
{
    public class MensajeLogEntityConfiguration : IEntityTypeConfiguration<MensajeLog>
    {
        public void Configure(EntityTypeBuilder<MensajeLog> entityConfiguration)
        {
            // almacen
            entityConfiguration.ToTable("LogMensajes");
            entityConfiguration.Property(log => log.Fecha).IsRequired();
            entityConfiguration.Property(log => log.Tipo).HasConversion<string>().HasMaxLength(50).IsRequired();
            entityConfiguration.Property(log => log.Mensaje).IsRequired();
            entityConfiguration.Property(log => log.Usuario).HasMaxLength(256).IsRequired(false);
        }
    }
}

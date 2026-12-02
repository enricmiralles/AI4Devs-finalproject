using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IrregularVerbs.Domain.Clientes;
using IrregularVerbs.Domain.Tareas;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    public class TareaEntityConfiguration : IEntityTypeConfiguration<Tarea>
    {
        public void Configure(EntityTypeBuilder<Tarea> entityConfiguration)
        {
            entityConfiguration.ToTable("Tareas");

            entityConfiguration.Ignore(t => t.Events);

            entityConfiguration.HasKey(t => t.Id);
            entityConfiguration.Property(t => t.Id).HasColumnName("idTarea").ValueGeneratedOnAdd();
            entityConfiguration.Property(t => t.Nombre).HasMaxLength(Tarea.NombreLongitudMaxima).IsRequired(true);
            entityConfiguration.Property(t => t.Estado).IsRequired(true);
            entityConfiguration.Property(t => t.IdCliente).HasColumnName("idCliente").IsRequired(true);

            // Cliente es otro agregado: la tarea solo guarda su id. Sin cascada: el borrado de un cliente con tareas lo rechaza
            // ClienteEliminadoEventHandler (la FK es la red de seguridad).
            entityConfiguration.HasOne<Cliente>().WithMany().HasForeignKey(t => t.IdCliente).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

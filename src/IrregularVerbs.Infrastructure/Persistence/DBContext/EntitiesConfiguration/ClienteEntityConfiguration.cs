using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IrregularVerbs.Domain.Clientes;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    public class ClienteEntityConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> entityConfiguration)
        {
            entityConfiguration.ToTable("Clientes");

            entityConfiguration.Ignore(c => c.Events);

            entityConfiguration.HasKey(c => c.Id);
            entityConfiguration.Property(c => c.Id).HasColumnName("idCliente").ValueGeneratedOnAdd();
            entityConfiguration.Property(c => c.Nombre).HasMaxLength(Cliente.NombreLongitudMaxima).IsRequired(true);
            entityConfiguration.Property(c => c.Estado).IsRequired(true);
        }
    }
}

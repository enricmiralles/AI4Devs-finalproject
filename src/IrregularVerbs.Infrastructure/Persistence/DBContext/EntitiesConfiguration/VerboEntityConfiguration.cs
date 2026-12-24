using IrregularVerbs.Domain.Verbos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    /// <summary>
    /// Catálogo de verbos: <c>Verbos</c>, <c>FormasVerbo</c> y <c>TraduccionesVerbo</c>. Los índices únicos sobre
    /// <c>lower()</c> (infinitivo y traducciones) no se pueden declarar aquí: están en SQL en la migración.
    /// </summary>
    public class VerboEntityConfiguration : IEntityTypeConfiguration<Verbo>
    {
        public void Configure(EntityTypeBuilder<Verbo> entityConfiguration)
        {
            entityConfiguration.ToTable("Verbos");

            entityConfiguration.Ignore(v => v.Infinitivo);
            entityConfiguration.Ignore(v => v.PasadoSimple);
            entityConfiguration.Ignore(v => v.Participio);
            entityConfiguration.Ignore(v => v.TraduccionPrincipal);

            entityConfiguration.Property(v => v.Activo).HasDefaultValue(true).IsRequired();
            entityConfiguration.Property(v => v.Imagen).HasMaxLength(200);
            entityConfiguration.Property(v => v.ModificadoPor).HasMaxLength(256);

            entityConfiguration.OwnsMany(v => v.Formas, formas =>
            {
                formas.ToTable("FormasVerbo", tabla => tabla.HasCheckConstraint(
                    "CK_FormasVerbo_Combinacion", "(\"Combinacion\" = 1) = (\"Palabra2\" IS NULL)"));
                formas.WithOwner().HasForeignKey("VerboId");
                formas.HasKey("VerboId", nameof(FormaVerbo.Forma));
                formas.Property(f => f.Forma).HasConversion<short>().ValueGeneratedNever();
                formas.Property(f => f.Palabra1).HasMaxLength(FormaVerbo.PalabraLongitudMaxima).IsRequired();
                formas.Property(f => f.Palabra2).HasMaxLength(FormaVerbo.PalabraLongitudMaxima);
                formas.Property(f => f.Combinacion).HasConversion<short>();
            });

            entityConfiguration.OwnsMany(v => v.Traducciones, traducciones =>
            {
                traducciones.ToTable("TraduccionesVerbo");
                traducciones.WithOwner().HasForeignKey("VerboId");
                traducciones.HasKey(t => t.Id);
                traducciones.Property(t => t.Id).ValueGeneratedOnAdd();
                traducciones.Property(t => t.Texto).HasMaxLength(TraduccionVerbo.TextoLongitudMaxima).IsRequired();
                traducciones.Property(t => t.EsPrincipal).HasDefaultValue(false);

                // Una sola principal por verbo.
                traducciones.HasIndex("VerboId").IsUnique().HasFilter("\"EsPrincipal\"");
            });
        }
    }
}

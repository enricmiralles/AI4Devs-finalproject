using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    /// <summary>Rondas y sus verbos: <c>Rondas</c> y <c>RondaVerbos</c>.</summary>
    public class RondaEntityConfiguration : IEntityTypeConfiguration<Ronda>
    {
        /// <summary>Índice único del nombre en el curso: lo reconoce el repositorio para traducir su violación.</summary>
        public const string IndiceNombre = "IX_Rondas_CursoId_NombreNormalizado";

        public void Configure(EntityTypeBuilder<Ronda> entityConfiguration)
        {
            entityConfiguration.ToTable("Rondas", tabla =>
            {
                tabla.HasCheckConstraint("CK_Rondas_Fechas", "\"FechaFin\" >= \"FechaInicio\"");
                tabla.HasCheckConstraint("CK_Rondas_Maximo", "\"MaximoVerbosPrueba\" > 0");
            });

            entityConfiguration.Ignore(r => r.Events);

            entityConfiguration.Property(r => r.Nombre).HasMaxLength(Ronda.NombreLongitudMaxima).IsRequired();
            entityConfiguration.Property(r => r.NombreNormalizado).HasMaxLength(Ronda.NombreLongitudMaxima).IsRequired();
            entityConfiguration.Property(r => r.VersionVerbos).HasDefaultValue(1);

            entityConfiguration.HasOne<Curso>().WithMany().HasForeignKey(r => r.CursoId).OnDelete(DeleteBehavior.Restrict);
            entityConfiguration.HasMany(r => r.Verbos).WithOne().HasForeignKey(v => v.RondaId).OnDelete(DeleteBehavior.Cascade);

            entityConfiguration.HasIndex(r => new { r.CursoId, r.NombreNormalizado }).IsUnique().HasDatabaseName(IndiceNombre);
        }
    }

    public class RondaVerboEntityConfiguration : IEntityTypeConfiguration<RondaVerbo>
    {
        public void Configure(EntityTypeBuilder<RondaVerbo> entityConfiguration)
        {
            entityConfiguration.ToTable("RondaVerbos");
            entityConfiguration.HasKey(v => new { v.RondaId, v.VerboId });

            // Impide borrar un verbo que está en alguna ronda.
            entityConfiguration.HasOne<Verbo>().WithMany().HasForeignKey(v => v.VerboId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

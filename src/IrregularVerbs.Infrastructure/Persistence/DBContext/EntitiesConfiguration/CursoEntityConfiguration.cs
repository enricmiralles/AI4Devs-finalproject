using IrregularVerbs.Domain.Cursos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usuario = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration
{
    /// <summary>Cursos y sus alumnos: <c>Cursos</c> y <c>CursoAlumnos</c>.</summary>
    public class CursoEntityConfiguration : IEntityTypeConfiguration<Curso>
    {
        public void Configure(EntityTypeBuilder<Curso> entityConfiguration)
        {
            entityConfiguration.ToTable("Cursos");

            entityConfiguration.Property(c => c.Nombre).HasMaxLength(Curso.NombreLongitudMaxima).IsRequired();
            entityConfiguration.Property(c => c.NombreNormalizado).HasMaxLength(Curso.NombreLongitudMaxima).IsRequired();
            entityConfiguration.Property(c => c.Finalizado).HasDefaultValue(false);

            entityConfiguration.HasOne<Usuario>().WithMany().HasForeignKey(c => c.ProfesorId).OnDelete(DeleteBehavior.Restrict);

            // No es una entidad "owned": se borraría en cascada con el curso.
            entityConfiguration.HasMany(c => c.Alumnos).WithOne().HasForeignKey(a => a.CursoId).OnDelete(DeleteBehavior.Restrict);

            entityConfiguration.HasIndex(c => new { c.ProfesorId, c.NombreNormalizado }).IsUnique();
        }
    }

    public class CursoAlumnoEntityConfiguration : IEntityTypeConfiguration<CursoAlumno>
    {
        public void Configure(EntityTypeBuilder<CursoAlumno> entityConfiguration)
        {
            entityConfiguration.ToTable("CursoAlumnos");

            entityConfiguration.HasOne<Usuario>().WithMany().HasForeignKey(a => a.AlumnoId).OnDelete(DeleteBehavior.Restrict);

            entityConfiguration.HasIndex(a => new { a.CursoId, a.AlumnoId }).IsUnique();
            entityConfiguration.HasIndex(a => a.AlumnoId).HasFilter("\"FechaBaja\" IS NULL");
        }
    }
}

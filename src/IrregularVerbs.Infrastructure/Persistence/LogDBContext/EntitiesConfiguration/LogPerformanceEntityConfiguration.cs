using IrregularVerbs.Application.Behaviours.LogPerformance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IrregularVerbs.Infrastructure.Persistence.LogDBContext.EntitiesConfiguration
{
    public class LogPerformanceEntityConfiguration : IEntityTypeConfiguration<LogPerformanceEntity>
    {
        public void Configure(EntityTypeBuilder<LogPerformanceEntity> builder)
        {
            builder.ToTable("LogAcciones");

            builder.Property<long>("Id")
                        .ValueGeneratedOnAdd();

            builder.Property<string>("Accion")
                .IsRequired();

            builder.Property<string>("ActionObject")
                .IsRequired(false);

            builder.Property<DateTime>("Date");

            builder.Property<string>("Error")
                .IsRequired(false);

            builder.Property<double?>("Miliseconds");

            builder.Property<string>("RequestBody")
                .IsRequired(false);

            builder.Property<string>("RequestID")
                .IsRequired();

            builder.Property<string>("RequestURL")
                .IsRequired();

            builder.Property<string>("User")
                .IsRequired();

            builder.HasKey("Id");
        }
    }
}

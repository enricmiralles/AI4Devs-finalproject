// <copyright file="DbContextFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace IrregularVerbs.Infrastructure.Persistence.DBContext
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;

    public class DbContextFactory : IDesignTimeDbContextFactory<DbContext>
    {
        /// <inheritdoc/>
        public DbContext CreateDbContext(string[] args)
        {
            // Cargar la configuración: appsettings.json, User Secrets y variables de entorno
            var configuration = ConfiguracionTiempoDiseno.Cargar();

            // Configurar las opciones del DbContext
            var optionsBuilder = new DbContextOptionsBuilder<DbContext>();
            ConfiguracionPostgreSql.UsarPostgreSql(optionsBuilder, configuration.GetConnectionString("DefaultConnection"));

            // Crear una instancia del contexto
            return new DbContext(
                new NoOpDomainEventService(), // Usa un servicio vacío para diseño
                null, // Logger opcional
                optionsBuilder.Options);
        }
    }

    // Implementación vacía para IDomainEventService
    public class NoOpDomainEventService : IrregularVerbs.Application.Interfaces.IDomainEventService
    {
        /// <inheritdoc/>
        public async Task Publish(IrregularVerbs.Domain.Common.Events.DomainEvent domainEvent)
        {
            // No hace nada en tiempo de diseño
            return;
        }
    }
}

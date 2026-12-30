using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Domain.Rondas.Events;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MediatR;
using Npgsql;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Testcontainers.PostgreSql;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests
{
    /// <summary>
    /// Arranca la aplicación completa (IrregularVerbsWeb) contra un PostgreSQL real. Al arrancar, la app aplica las
    /// migraciones y hace el seed (DatabaseInitializer + OpenIddctWorker).
    /// Por defecto levanta un PostgreSQL con pgvector en Docker (Testcontainers). Si está definida la variable de entorno
    /// <see cref="VariablePostgreSqlExterno"/> con una cadena de conexión a un PostgreSQL ya existente (p. ej. el local),
    /// usa ese servidor en lugar de Docker: crea una base de datos temporal con nombre único y la elimina al terminar.
    /// Se comparte entre todas las clases de test de la colección <see cref="IntegrationCollection"/>.
    /// La app arranca en el entorno <see cref="EntornoTests"/> (<c>appsettings.Test.json</c>, sin User Secrets) y las variables
    /// del fichero <c>.env.tests</c> de la raíz se cargan antes de crear la factoría (<see cref="FicheroEnvTests"/>).
    /// </summary>
    public sealed class IrregularVerbsWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        /// <summary>Entorno de ASP.NET de los tests: carga <c>appsettings.json</c> + <c>appsettings.Test.json</c>.</summary>
        public const string EntornoTests = "Test";

        // Antes que los inicializadores de instancia: _servidorExterno ya puede venir de .env.tests.
        static IrregularVerbsWebFactory() => FicheroEnvTests.Cargar();

        /// <summary>
        /// Cadena de conexión a un PostgreSQL existente (sin base de datos concreta; con la extensión pgvector instalada) para no
        /// usar Docker.
        /// </summary>
        public const string VariablePostgreSqlExterno = "IRREGULARVERBS_TESTS_POSTGRESQL";

        /// <summary>Cuenta administradora inicial en los tests (sobrescribe <c>Autenticacion:UsuarioAdmin</c> de las variables de entorno).</summary>
        public const string EmailAdministradorInicial = "admin.inicial@ejemplo.es";

        /// <summary>Contraseña inicial que le pone el seed a la cuenta administradora.</summary>
        public const string PasswordAdministradorInicial = "P@ssword";

        /// <summary>Usuarios de los alumnos del curso de pruebas en los tests.</summary>
        public const string EmailAlumnoPruebas1 = "alumno1.pruebas@example.com";

        public const string EmailAlumnoPruebas2 = "alumno2.pruebas@example.com";

        public const string PasswordAlumnoPruebas = "Alumno-Pruebas1";

        /// <summary>Lista de <c>Autenticacion:AlumnosPruebas</c> de los tests.</summary>
        public const string AlumnosPruebas =
            $$"""[{"Email":"{{EmailAlumnoPruebas1}}","Password":"{{PasswordAlumnoPruebas}}","Nombre":"Alumno 1","Apellidos":"de pruebas"},{"Email":"{{EmailAlumnoPruebas2}}","Password":"{{PasswordAlumnoPruebas}}","Nombre":"Alumno 2"}]""";

        private readonly string? _servidorExterno = Environment.GetEnvironmentVariable(VariablePostgreSqlExterno);
        private readonly PostgreSqlContainer? _postgreSql;
        private string? _nombreBaseDatosExterna;

        /// <summary>Imagen de PostgreSQL (con pgvector) de los tests: la misma que el servicio <c>db</c> de <c>docker-compose.yml</c>.</summary>
        private const string ImagenPostgreSql = "pgvector/pgvector:0.8.7-pg19";

        public IrregularVerbsWebFactory()
        {
            if (string.IsNullOrWhiteSpace(_servidorExterno))
            {
                _servidorExterno = null;
                _postgreSql = new PostgreSqlBuilder(ImagenPostgreSql).Build();
            }
        }

        public string ConnectionString { get; private set; } = string.Empty;

        /// <summary>
        /// Reloj de la app (<see cref="TimeProvider"/>), único para toda la colección. Arranca en la hora real y no avanza solo:
        /// los tests de fechas lo fijan con <c>SetUtcNow</c> y crean sus propios datos.
        /// </summary>
        public RelojDePrueba Reloj { get; } = new();

        /// <summary>Correos de cuenta "enviados" por la app (enlaces de confirmación y de restablecimiento).</summary>
        public CorreoDePrueba Correo { get; } = new();

        /// <summary>
        /// Proveedor de claims de prueba (<see cref="IProveedorClaimsUsuario"/>): sin claims fijados no emite nada, así que
        /// solo afecta a las cuentas de los tests que lo usan.
        /// </summary>
        public ProveedorClaimsDePrueba ProveedorClaims { get; } = new();

        /// <summary>Actividad simulada de las rondas: solo afecta a las que la fijan.</summary>
        public ActividadRondaDePrueba ActividadRondas { get; } = new();

        /// <summary>Avisos y errores que escribe la app.</summary>
        public LogDePrueba Logs { get; } = new();

        public async ValueTask InitializeAsync()
        {
            if (_postgreSql is not null)
            {
                await _postgreSql.StartAsync();

                ConnectionString = new NpgsqlConnectionStringBuilder(_postgreSql.GetConnectionString())
                {
                    Database = "IrregularVerbsWeb_IntegrationTests",
                }.ConnectionString;
            }
            else
            {
                // En minúsculas: PostgreSQL pasa a minúsculas los identificadores sin comillas.
                _nombreBaseDatosExterna = $"irregularverbsweb_it_{Guid.NewGuid():N}";

                ConnectionString = new NpgsqlConnectionStringBuilder(_servidorExterno!)
                {
                    Database = _nombreBaseDatosExterna,
                }.ConnectionString;
            }
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Entorno Test: appsettings.Test.json y sin User Secrets (solo se cargan en Development), así que la configuración
            // local de la persona no afecta a los tests. OpenIddict sigue usando sus certificados de desarrollo (no es Production).
            builder.UseEnvironment(EntornoTests);

            // UseSetting llega a la configuración antes de que Program.cs lea builder.Configuration, y tiene prioridad sobre
            // las variables de entorno (también las que carga .env.tests).
            builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
            // Ambos contextos comparten la misma base de datos en los tests.
            builder.UseSetting("ConnectionStrings:LogConnection", ConnectionString);

            // Sin proveedor de correo: no se envían correos reales por Graph. Los correos de cuenta los captura
            // CorreoDePrueba (ver ConfigureTestServices), así que se puede exigir la confirmación del email.
            builder.UseSetting("EmailProvider:Provider", "None");
            builder.UseSetting("Autenticacion:ConfirmarEmail:RequiereConfirmarEmail", "true");

            builder.UseSetting("Autenticacion:UsuarioAdmin", EmailAdministradorInicial);
            builder.UseSetting("Autenticacion:PasswordUsuarioAdmin", PasswordAdministradorInicial);
            builder.UseSetting("Autenticacion:AlumnosPruebas", AlumnosPruebas);

            // Registro abierto de cuentas, del que dependen los tests de registro. La app lo trae cerrado por defecto
            // (ADR-T-0004, sin autorregistro) y se fuerza aquí para probar esa funcionalidad; los tests que lo prueban
            // cerrado usan WithWebHostBuilder.
            builder.UseSetting("Autenticacion:UserRegistration", "true");

            // Dirección con la que la app se llama a sí misma (prerender). En los tests no escucha en ningún puerto, así que se
            // fija una que no sea la de desarrollo (7087): si no, con el stack de desarrollo en marcha, esas llamadas llegarían
            // a otra app. Server:BaseURL no se toca (los tests comprueban sus valores por defecto).
            builder.UseSetting("Server:InternalURL", "https://localhost:7287");

            // Reloj simulado y compartido por toda la colección: cada test que dependa de la fecha la fija al empezar.
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(Reloj);

                services.RemoveAll<IEmailSender<UsuarioDominio>>();
                services.AddSingleton<IEmailSender<UsuarioDominio>>(Correo);

                services.RemoveAll<ICorreoCredenciales>();
                services.AddSingleton<ICorreoCredenciales>(Correo);

                services.AddSingleton<IProveedorActividadRonda>(ActividadRondas);
                services.AddSingleton<INotificationHandler<DomainEventNotification<VerbosRondaCambiadosEvent>>>(ActividadRondas);
                services.AddSingleton<INotificationHandler<DomainEventNotification<RondaSinVerbosEvent>>>(ActividadRondas);
                services.AddSingleton<INotificationHandler<DomainEventNotification<RondaBorradaEvent>>>(ActividadRondas);

                services.AddLogging(logging => logging.AddProvider(Logs));

                // Proveedor de claims, política de claim y endpoint de prueba (specs/autorizacion).
                services.AddSingleton<IProveedorClaimsUsuario>(ProveedorClaims);
                services.Configure<AuthorizationOptions>(options =>
                    options.AddPolicy(PoliticaDePrueba.Departamento, policy => policy.RequireClaim(PoliticaDePrueba.TipoClaimDepartamento)));
                services.AddTransient<IRequestHandler<PruebaDepartamentoQuery, string>, PruebaDepartamentoQueryHandler>();
                services.AddControllers().AddApplicationPart(typeof(IrregularVerbsWebFactory).Assembly);

                // El token Bearer se valida contra los metadatos de la propia app: se piden al servidor de pruebas.
                services.Configure<JwtBearerOptions>("Bearer", options => options.BackchannelHttpHandler = new ManejadorServidorDePrueba(() => Server));
            });
        }

        // En xUnit v3 IAsyncLifetime hereda de IAsyncDisposable: xUnit llama a este DisposeAsync de la factoría.
        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();

            if (_postgreSql is not null)
            {
                await _postgreSql.DisposeAsync();
            }
            else if (_nombreBaseDatosExterna is not null)
            {
                await EliminarBaseDatosExternaAsync();
            }
        }

        private async Task EliminarBaseDatosExternaAsync()
        {
            // Las conexiones del pool mantendrían abierta la base de datos.
            NpgsqlConnection.ClearAllPools();

            var postgres = new NpgsqlConnectionStringBuilder(_servidorExterno!) { Database = "postgres" };

            await using var conexion = new NpgsqlConnection(postgres.ConnectionString);
            await conexion.OpenAsync();

            await using var comando = conexion.CreateCommand();
            // WITH (FORCE) cierra las conexiones que queden abiertas (equivale a SINGLE_USER WITH ROLLBACK IMMEDIATE).
            comando.CommandText = $"DROP DATABASE IF EXISTS \"{_nombreBaseDatosExterna}\" WITH (FORCE)";
            await comando.ExecuteNonQueryAsync();
        }
    }

    [CollectionDefinition(Name)]
    public sealed class IntegrationCollection : ICollectionFixture<IrregularVerbsWebFactory>
    {
        public const string Name = "Integration";
    }
}

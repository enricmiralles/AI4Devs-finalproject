# Tasks

Historia: E03-HU14. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md) y [AGENTS.md](../../../AGENTS.md). Los cambios en `docs/` y `AGENTS.md` se proponen y
se aplican con la confirmación del usuario. La API no cambia: no se sube `VersionCliente.Actual` ni `Version`. No hay requests de
MediatR nuevos, así que no hay marcas de autorización que añadir.

## 1. Dominio (AGENTS.md "Arquitectura", localizacion.md "Recursos y claves")

- [ ] 1.1 Claves `CursoNombreNoValido` y `CursoAlumnoRepetido` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (design, decisión 7). Verificación: `RecursoTextosTests` en verde.
- [ ] 1.2 `Curso` y `CursoAlumno` en `Domain/Cursos` (decisión 1). Verificación: unit tests `CursoTests` — nace sin finalizar y sin alumnos, recorta y normaliza el nombre, rechaza el vacío y el de más de 100 caracteres, añade un alumno con su fecha y sin baja, rechaza al alumno repetido.

## 2. Persistencia (backend.md "EF Core" y "Persistencia")

- [ ] 2.1 Configuración de `Curso` y `CursoAlumno`, `DbSet` y migración `Cursos` con sus FK `Restrict`, índices únicos e índice filtrado (decisión 2). Verificación: tests de integración `Cursos/PersistenciaCursosTests` — guarda y lee un curso con su alumno; la BD rechaza el nombre repetido del mismo profesor, lo admite para otro profesor y rechaza un alumno repetido en un curso.
- [ ] 2.2 `IRepositoryCurso` y `RepositoryCurso`, registrado en `AddInfraestructure` (decisión 6). Verificación: tests de integración `Cursos/RepositoryCursoTests` — `ListarPorProfesorAsync` devuelve solo los cursos de ese profesor, con sus alumnos (RN2); `ObtenerActivoDeAlumnoAsync` devuelve el curso activo y `null` sin curso, con el curso finalizado o con el alumno dado de baja (estados preparados por SQL).

## 3. Configuración (AGENTS.md "Configuración sensible", tests.md "Entorno `Test`")

- [ ] 3.1 Claves `Autenticacion:UsuarioAlumnoPruebas` y `PasswordUsuarioAlumnoPruebas` en `appsettings.json` (vacías), `.env.example` y `.env.tests.example`, comprobadas en `ComprobarConfiguracionObligatoria` (decisión 5), e informadas con `UseSetting` en `IrregularVerbsWebFactory`. Verificación: tests de integración `Cursos/ConfiguracionAlumnoPruebasTests` — la app no arranca si falta cada una, nombrándola, ni si el usuario coincide con el de la cuenta administradora con otras mayúsculas; el resto de la suite sigue arrancando.
- [ ] 3.2 Proponer al usuario el cambio de `AGENTS.md`: las dos claves en la tabla de "Configuración sensible" y en los comandos de User Secrets. Verificación: diff aprobado por el usuario.

## 4. Precarga (backend.md "EF Core", autenticacion.md "Cuentas de usuario")

- [ ] 4.1 `CursoPruebasSeed`, llamado al final del seed de `OpenIddctWorker`, en una transacción (decisiones 3 y 4). Verificación: tests de integración `Cursos/CursoPruebasPrecargadoTests` sobre una BD propia recién creada — un único curso «Curso de pruebas», activo, con un único alumno (CA1); la cuenta inicial tiene los dos perfiles (CA1); el alumno inicia sesión por el formulario con los valores de la configuración, sin cambio obligatorio de contraseña, sin perfiles, y `ObtenerActivoDeAlumnoAsync` devuelve el curso (CA2); aparece en `/api/usuarios` (RN1).
- [ ] 4.2 Arranques posteriores e instalaciones existentes (decisión 3). Verificación: en la misma clase — un segundo arranque no cambia el curso ni los sellos y contraseñas de las cuentas, tampoco con otra contraseña en la configuración; no devuelve el perfil de profesor retirado (RN3); en una BD sin cursos con una cuenta que ya tiene el usuario del alumno, se añade al curso sin modificarla; si la contraseña no cumple la política, no arranca y no queda ni curso, ni cuenta, ni perfil de profesor.
- [ ] 4.3 Adaptar los tests que dependen de los perfiles de la cuenta inicial: el de `PerfilAdministradorApiTests` que se los quita le devuelve los dos al terminar. Verificación: los tests de `Usuarios` y `Roles` en verde en la misma ejecución que los de `Cursos`.
- [ ] 4.4 Proponer al usuario el cambio de `backend.md` ("EF Core"): los cursos en `DbContext` y la precarga del curso de pruebas en la descripción del seed. Verificación: diff aprobado por el usuario.

## 5. Comprobación de conjunto

- [ ] 5.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` (incluye `ReferenciasProyectosTests`) y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.
- [ ] 5.2 App en marcha con `docker compose` sobre una BD nueva: entrar con la cuenta administradora y con el alumno de pruebas. Verificación: los dos entran, `/usuarios` muestra los perfiles esperados y ninguna pantalla ni menú ofrece acciones de cursos (CA3, R5).

## Workflow follow-up

- CA1 y CA2 se completan en pantalla con E04-HU01 y E08-HU01 (ver "Fuera de alcance" en `proposal.md`).
- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR (avisando de las dos claves nuevas) y sugerencia de
  `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

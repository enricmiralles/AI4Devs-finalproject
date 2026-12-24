# Tasks

Historia: E03-HU14. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md) y [AGENTS.md](../../../AGENTS.md). Los cambios en `docs/` y `AGENTS.md` se proponen y
se aplican con la confirmación del usuario. La API no cambia: no se sube `VersionCliente.Actual` ni `Version`. No hay requests de
MediatR nuevos, así que no hay marcas de autorización que añadir.

## 1. Dominio (AGENTS.md "Arquitectura", localizacion.md "Recursos y claves")

- [x] 1.1 Claves `CursoNombreNoValido` y `CursoAlumnoRepetido` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (design, decisión 7). Verificación: `RecursoTextosTests` en verde.
- [x] 1.2 `TextoBusqueda.Normalizar` en `Shared` (decisión 1). Verificación: unit tests — recorta, pasa a minúsculas y quita los acentos, y dos textos que `Contiene` considera iguales dan el mismo resultado.
- [x] 1.3 `Curso` y `CursoAlumno` en `Domain/Cursos` (decisión 1). Verificación: unit tests `CursoTests` — nace sin finalizar y sin alumnos, recorta el nombre y lo normaliza sin mayúsculas ni acentos, rechaza el vacío y el de más de 100 caracteres, añade un alumno con su fecha y sin baja, rechaza al alumno repetido y admite como alumno a su propio profesor.

## 2. Persistencia (backend.md "EF Core" y "Persistencia")

- [x] 2.1 Configuración de `Curso` y `CursoAlumno`, `DbSet` y migración `Cursos` con sus FK `Restrict` (`HasMany`, no `OwnsMany`), índices únicos e índice filtrado (decisión 2). Verificación: tests de integración `Cursos/PersistenciaCursosTests` — guarda y lee un curso con su alumno; la BD rechaza el nombre repetido del mismo profesor (también con otras mayúsculas o acentos), rechaza borrar un curso con alumnos, lo admite para otro profesor y rechaza un alumno repetido en un curso.
- [x] 2.2 `IRepositoryCurso` y `RepositoryCurso`, registrado en `AddInfraestructure` (decisión 6). Verificación: tests de integración `Cursos/RepositoryCursoTests` — `ListarPorProfesorAsync` devuelve solo los cursos de ese profesor, con sus alumnos (RN2); `ObtenerActivoDeAlumnoAsync` devuelve el curso activo y `null` sin curso, con el curso finalizado o con el alumno dado de baja (estados preparados por SQL).

## 3. Configuración (AGENTS.md "Configuración sensible", tests.md "Entorno `Test`")

- [x] 3.1 `AlumnosPruebasConfiguracion`, que lee y valida la lista JSON de `Autenticacion:AlumnosPruebas` (design, decisión 5); la clave en `appsettings.json` (vacía), `.env.example` y `.env.tests.example` (dos alumnos de ejemplo y el aviso sobre `$` y las comillas); la comprobación en `ComprobarConfiguracionObligatoria`, y la lista con `UseSetting` en `IrregularVerbsWebFactory`. Verificación: tests `Cursos/AlumnosPruebasConfiguracionTests` — lee varios alumnos, con y sin apellidos; rechaza la clave ausente, el JSON mal formado, la lista vacía, un alumno sin correo, contraseña o nombre, un dato de más de 200 caracteres, un correo repetido y el de la cuenta administradora (con otras mayúsculas y espacios), con mensajes que no contienen ninguna contraseña — y un test de integración en el que la app no arranca con una lista no válida.
- [x] 3.2 Proponer al usuario el cambio de `AGENTS.md`: la clave en la tabla de "Configuración sensible" y en los comandos de User Secrets, con un ejemplo del JSON. Verificación: diff aprobado por el usuario; el comando de ejemplo guarda un valor que la app lee.

## 4. Precarga (backend.md "EF Core", autenticacion.md "Cuentas de usuario")

- [x] 4.1 `CursoPruebasSeed`, llamado al final del seed de `OpenIddctWorker`, en una transacción (decisiones 3 y 4). Verificación: tests de integración `Cursos/CursoPruebasPrecargadoTests` sobre una BD propia recién creada y con dos alumnos en la lista — un único curso «Curso de pruebas», activo, con tres alumnos: la cuenta inicial y los dos de la lista (CA1); la cuenta inicial tiene los dos perfiles y es la profesora (CA1); cada alumno inicia sesión por el formulario con los valores de la configuración, sin cambio obligatorio de contraseña, sin perfiles, y `ObtenerActivoDeAlumnoAsync` devuelve el curso, también a la cuenta inicial (CA2); aparecen en `/api/usuarios` (RN1).
- [x] 4.2 Arranques posteriores e instalaciones existentes (decisión 3). Verificación: en la misma clase — un segundo arranque con la misma lista no cambia nada; con un alumno más en la lista, lo crea y lo añade y los demás conservan sellos y contraseñas (CA4); con otra contraseña u otro nombre para uno existente, o sin él en la lista, no cambia nada (R7); un alumno dado de baja por SQL no vuelve al curso; no devuelve el perfil de profesor retirado (RN3); en una BD sin cursos con una cuenta que ya tiene el usuario de un alumno, la añade sin modificarla; con cursos pero sin el de pruebas, o con este finalizado, no hace nada; un alumno nuevo de la lista cuya cuenta ya está en otro curso activo no se añade; si una contraseña no cumple la política, no arranca y no queda ni curso, ni cuentas, ni perfil de profesor.
- [x] 4.3 Adaptar los tests que dependen de los perfiles de la cuenta inicial: el de `PerfilAdministradorApiTests` que se los quita le devuelve los dos al terminar. Verificación: los tests de `Usuarios` y `Roles` en verde en la misma ejecución que los de `Cursos`.
- [x] 4.4 Proponer al usuario el cambio de `backend.md` ("EF Core"): los cursos en `DbContext` y la precarga del curso de pruebas en la descripción del seed. Verificación: diff aprobado por el usuario. Propuesto y no aplicado: el usuario decide no actualizar `backend.md`.
- [x] 4.5 Proponer al usuario el cambio de `readme.md`: la lista de alumnos de pruebas en la preparación de `.env` y de User Secrets, y en "Cursos (E03, E13)" que la cuenta administradora inicial es también alumna y los demás salen de la configuración. Verificación: diff aprobado por el usuario; siguiendo el readme desde cero, la app arranca.

## 5. Comprobación de conjunto

- [x] 5.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` (incluye `ReferenciasProyectosTests`) y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.
- [x] 5.2 App en marcha con `docker compose` sobre una BD nueva: entrar con la cuenta administradora y con dos alumnos de pruebas de la lista de `.env`. Verificación: todos entran, `/usuarios` muestra los perfiles esperados y ninguna pantalla ni menú ofrece acciones de cursos (CA3, R5).

## Workflow follow-up

- CA1 y CA2 se completan en pantalla con E04-HU01 y E08-HU01 (ver "Fuera de alcance" en `proposal.md`).
- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR (avisando de la clave nueva) y sugerencia de
  `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

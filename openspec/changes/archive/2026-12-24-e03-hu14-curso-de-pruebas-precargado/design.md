# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("EF Core", "Arquitectura del servidor"),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Cuentas de usuario"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) ("Recursos y claves"),
[tests.md](../../../docs/dev-standards/tests.md) y las capas de [AGENTS.md](../../../AGENTS.md). Motivación y alcance:
`proposal.md`; requisitos: `specs/cursos`.

## Context

- **Arranque.** `Program.cs` valida la configuración (`ComprobarConfiguracionObligatoria`), aplica las migraciones y arranca
  `OpenIddctWorker`, que crea los roles y, si no existe, la cuenta administradora. Si ya existe, no la modifica.
- **Modelo de datos.** [readme.md](../../../readme.md) ("Cursos (E03, E13)") ya define `Cursos` y `CursoAlumnos`.
- **Precedente.** `Verbo` (`Domain/Verbos`) es el patrón de agregado, configuración de EF y repositorio de lectura.
- **Tests.** Todos los de integración comparten una app y una BD.
  `El_administrador_inicial_pierde_el_perfil_como_cualquier_cuenta_y_el_reinicio_no_se_lo_devuelve` le quita todos los perfiles a
  la cuenta inicial y al terminar solo le devuelve el de administrador.

## Goals / Non-Goals

**Goals:** tablas de cursos definitivas, que E04 a E08 y E13 usen sin rehacerlas; precarga idempotente.

**Non-Goals:** query de MediatR, DTO, endpoint o pantalla de cursos; métodos del agregado para renombrar, finalizar o dar de baja
(E13); sincronización de caché de cursos.

## Decisions

1. **Agregado `Curso`** (`Domain/Cursos`, `IAggregateRoot<int>`), según el modelo de datos del readme.
   - `Curso(nombre, profesorId, fechaCreacion)` recorta el nombre y exige de 1 a 100 caracteres (`CursoNombreNoValido`); nace sin
     finalizar. `NombreNormalizado` es el nombre recortado, en minúsculas y sin acentos, según la
     convención `*Normalizado` del readme. Lo calcula `TextoBusqueda.Normalizar` (`Shared`), nuevo, con el mismo criterio que
     `Contiene`; lo reutilizará `Ronda` (E04).
   - `AnadirAlumno(alumnoId, fechaAlta)` crea el `CursoAlumno`, entidad del agregado; rechaza a quien ya está (`CursoAlumnoRepetido`)
     y admite al propio profesor.
   - Las fechas son UTC y las informa quien llama. `ProfesorId` y `AlumnoId` son ids, sin navegación a `Usuario`.
   - La regla «un solo curso activo por alumno» afecta a varios cursos y llega al dominio con E13-HU03. Hasta entonces la
     cumple la precarga, la única que añade alumnos (decisión 3).
   - Alternativa descartada: solo un marcador de «curso de pruebas» sin tablas. Obligaría a rehacer E04 a E08 al llegar E13.
2. **Tablas** `Cursos` y `CursoAlumnos` en `DbContext`, con las columnas del readme: `Nombre` y `NombreNormalizado` de 100,
   `Finalizado` con `false` por defecto, `FechaCreacion`, `FechaAlta` y `FechaBaja` (la única *nullable*) en `timestamptz` UTC, e
   `Id` propio en `CursoAlumnos`.
   - `CursoAlumno` se configura con `HasMany`, no con `OwnsMany` como las formas del verbo: una entidad *owned* se borra en cascada
     con su raíz y el readme exige `Restrict`. A cambio, el repositorio la carga con `Include`.
   - FK a `Usuarios` y de `CursoAlumnos` a `Cursos`, todas `Restrict`. Son relaciones de negocio reales, así que llevan FK
     (backend.md, "Trazabilidad de usuario"). Las cuentas no se eliminan, solo se desactivan, y no hace falta atender
     `UsuarioEliminadoEvent`.
   - Únicos (`ProfesorId`, `NombreNormalizado`) y (`CursoId`, `AlumnoId`); índice en `AlumnoId` con filtro `"FechaBaja" IS NULL`.
3. **Precarga en el arranque, no en una migración.** `CursoPruebasSeed` (host, junto a `OpenIddctWorker`), llamado al final de su
   seed, cuando ya existen los roles y la cuenta administradora.
   - Una migración de datos, como la del catálogo, no sirve: los alumnos salen de la configuración, el hash de la contraseña lo
     genera Identity y las migraciones se aplican antes de que exista la cuenta administradora.
   - **Sin ningún curso:** da el rol `Profesor` a la cuenta administradora si no lo tiene y crea el curso con ella como profesora y
     como alumna (E13-HU03 RN2 lo admite).
   - **Con cursos:** busca el de la cuenta administradora con el nombre «Curso de pruebas»; si no está (E13 podrá renombrarlo o
     pasarlo a otro profesor) o está finalizado, termina sin hacer nada. Los perfiles no se tocan nunca más (RN3).
   - **En ambos casos**, por cada alumno de la lista: busca la cuenta por su usuario y, si no existe, la crea; si no tiene ninguna
     fila en el curso ni está en otro curso activo (`ObtenerActivoDeAlumnoAsync`), lo añade; así se cumple «un solo curso activo
     por alumno». Una fila con `FechaBaja` cuenta como existente: una baja de E13 no se deshace al reiniciar.
     Nunca modifica una cuenta existente ni quita a nadie (R7).
   - Todo va en una transacción de `DbContext` (`UserManager` usa la misma instancia): un fallo no deja nada a medias, impide
     arrancar con el detalle y el siguiente arranque lo reintenta.
   - Usa `UserManager` directamente, como el resto de `OpenIddctWorker`: `CrearUsuarioCommand` exige una sesión de administrador y
     envía correos.
   - Alternativa descartada: usar la lista solo al crear el curso. Hasta E13 no habría forma de añadir alumnos sin una BD nueva
     (decisión del usuario).
4. **Cuentas de los alumnos.** `UserName` y `Email` recortados y en minúsculas; nombre y apellidos de la lista; `EmailConfirmed`,
   porque las direcciones son ficticias y no recibirían la confirmación; `DebeCambiarPassword = false` (R6); sin roles. La
   contraseña cumple la política de Identity o la aplicación no arranca, con un mensaje que indica el alumno y no la contraseña.
5. **Configuración.** Una sola clave, `Autenticacion:AlumnosPruebas`, con la lista serializada en JSON (decisión del usuario):

   ```
   Autenticacion__AlumnosPruebas=[{"Email":"alumno1@example.com","Password":"...","Nombre":"Alumno 1","Apellidos":"de pruebas"},{"Email":"alumno2@example.com","Password":"...","Nombre":"Alumno 2"}]
   ```

   - Es sensible: vacía en `appsettings.json` y con valor en User Secrets o `.env`.
   - `AlumnosPruebasConfiguracion` (host) la lee con `System.Text.Json` y devuelve los alumnos o los errores. La usan
     `ComprobarConfiguracionObligatoria` y el seed, para que haya una sola interpretación.
   - No se arranca si falta, no es un JSON válido, está vacía, un alumno no tiene `Email`, `Password` o `Nombre` (`Apellidos` es
     opcional), alguno pasa de 200 caracteres (el límite del alta de cuentas), un correo se repite o es el de `UsuarioAdmin` (sin espacios ni mayúsculas). Los mensajes indican la posición del
     alumno y el campo, nunca el contenido de la lista. Se comprueba en todos los arranques, antes de acceder a la BD.
   - En `.env` va en una línea y sin comillas alrededor. Comprobado con `docker compose config`: las comillas del JSON se conservan,
     pero Compose interpola `$`, así que una contraseña de la lista no debe llevarlo. `FicheroEnvTests` corta por el primer `=`, y
     el valor le llega entero.
   - Alternativas descartadas: una clave por dato y alumno (`AlumnosPruebas__0__Email`...), más larga de mantener en `.env`;
     contraseñas en el código (el repositorio es público), y arrancar sin la lista, que incumpliría R1 sin que nadie lo notara.
   - Los ejemplos usan `example.com`, dominio reservado que no pertenece a nadie.
6. **Lectura.** `IRepositoryCurso` (`Application/Cursos/IRepositories`), sin seguimiento de cambios:
   - `ListarPorProfesorAsync(profesorId)`: solo sus cursos, con sus alumnos (RN2; la usará E04-HU01).
   - `ObtenerActivoDeAlumnoAsync(alumnoId)`: el curso sin finalizar en el que está y no es baja, o `null` (la usará E08-HU01).
   - `ExisteAlgunoAsync()` y `Add(curso)`, para la precarga.
   - Filtran por la persona, no por su rol: la autorización la ponen los requests de las historias que las usen.
   - **Encaje con los endpoints del readme (4.2).** Este cambio no añade ninguno. Las dos lecturas cubren los datos de cursos de
     los primeros que harán falta: `GET /api/cursos` para el profesor (id, nombre, finalizado y alumnos; el número de rondas llega
     con E04) y el curso activo de `GET /api/mi-cuenta` (E08-HU01). Los demás de `/api/cursos` y `/api/cursos/{id}/alumnos` son
     gestión o consulta del administrador (E13).
7. **Claves de error** en `Textos` (es, ca): `CursoNombreNoValido` y `CursoAlumnoRepetido`. Ningún endpoint las devuelve todavía; las
   reutilizará E13.

No se propone ningún ADR: la decisión de negocio ya está en ADR-N-0026 y las técnicas siguen patrones existentes.

## Risks / Trade-offs

- [Un despliegue o un equipo de desarrollo sin la clave nueva deja de arrancar] → El mensaje de arranque la nombra; se
  documenta en `.env.example` y `AGENTS.md` y se avisa en el PR.
- [En producción quedan cuentas de pruebas con contraseñas conocidas por quien configura] → No tienen ningún perfil, las
  contraseñas son un secreto de cada instalación y el administrador puede cambiarlas o desactivar las cuentas (RN1).
- [Cambiar los datos o la contraseña de un alumno en la lista después de crearlo no tiene efecto] → Igual que la cuenta administradora; se
  indica en el comentario de `.env.example`.
- [El administrador cambia el correo de un alumno de pruebas y la lista conserva el antiguo: el siguiente arranque crea otra cuenta
  con él] → Hay que cambiarlo también en la lista; se indica en `.env.example`.
- [Dos instancias arrancan a la vez con la BD vacía] → El índice único de `Cursos` y el de `CursoAlumnos` impiden los duplicados: la segunda
  falla y, al reiniciarse, encuentra el curso.
- [Los tests que quitan perfiles a la cuenta inicial afectan a los del curso en la BD compartida] → Ese test le devuelve los dos
  perfiles al terminar, y los de la precarga desde cero usan una BD propia.

## Migration Plan

1. Informar la clave nueva en cada entorno (`.env`, User Secrets, `.env.tests`) antes de desplegar.
2. Al arrancar se aplica la migración de las tablas y después la precarga, en una BD nueva o en una existente.
3. Rollback: la versión anterior ignora las tablas y la clave nuevas; las cuentas de los alumnos y el perfil de profesor permanecen.

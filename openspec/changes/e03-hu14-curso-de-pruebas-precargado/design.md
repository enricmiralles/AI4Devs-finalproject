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
     finalizar. `NombreNormalizado` es el nombre recortado y en minúsculas invariantes (E13-HU01 RN3).
   - `AnadirAlumno(alumnoId, fechaAlta)` crea el `CursoAlumno`, entidad del agregado; rechaza a quien ya está (`CursoAlumnoRepetido`).
   - Las fechas son UTC y las informa quien llama. `ProfesorId` y `AlumnoId` son ids, sin navegación a `Usuario`.
   - La regla «un solo curso activo por alumno» afecta a varios cursos y llega con E13-HU03: con un único curso no se puede
     incumplir.
   - Alternativa descartada: solo un marcador de «curso de pruebas» sin tablas. Obligaría a rehacer E04 a E08 al llegar E13.
2. **Tablas** `Cursos` y `CursoAlumnos` en `DbContext`, con las columnas del readme.
   - FK a `Usuarios` y de `CursoAlumnos` a `Cursos`, todas `Restrict`. Son relaciones de negocio reales, así que llevan FK
     (backend.md, "Trazabilidad de usuario"). Las cuentas no se eliminan, solo se desactivan, y no hace falta atender
     `UsuarioEliminadoEvent`.
   - Únicos (`ProfesorId`, `NombreNormalizado`) y (`CursoId`, `AlumnoId`); índice en `AlumnoId` con filtro `"FechaBaja" IS NULL`.
3. **Precarga en el arranque, no en una migración.** `CursoPruebasSeed` (host, junto a `OpenIddctWorker`), llamado al final de su
   seed, cuando ya existen los roles y la cuenta administradora.
   - Una migración de datos, como la del catálogo, no sirve: el correo y la contraseña salen de la configuración, el hash lo
     genera Identity y las migraciones se aplican antes de que exista la cuenta administradora.
   - Si existe algún curso, termina sin leer ni escribir nada más. El curso es la marca de «ya precargado»: así no se devuelve el
     perfil de profesor retirado (RN3) ni se rehace la cuenta.
   - Si no existe: da el rol `Profesor` a la cuenta administradora si no lo tiene, busca o crea la cuenta del alumno y, por último,
     guarda el curso con su alumno en un solo `SaveChanges`. Todo va en una transacción de `DbContext` (`UserManager` usa la misma
     instancia): un fallo no deja nada a medias, impide arrancar con el detalle y el siguiente arranque lo reintenta.
   - Usa `UserManager` directamente, como el resto de `OpenIddctWorker`: `CrearUsuarioCommand` exige una sesión de administrador y
     envía correos.
4. **Cuenta del alumno.** `UserName` y `Email` recortados y en minúsculas; nombre «Alumno» y apellidos «de pruebas»; `EmailConfirmed`,
   porque la dirección es ficticia y no recibiría la confirmación; `DebeCambiarPassword = false` (R6); sin roles. La contraseña
   cumple la política de Identity o la aplicación no arranca. Una cuenta que ya exista con ese correo se añade sin modificarla.
5. **Configuración.** `Autenticacion:UsuarioAlumnoPruebas` y `Autenticacion:PasswordUsuarioAlumnoPruebas`, junto a las de la cuenta
   administradora y con su mismo tratamiento: vacías en `appsettings.json`, en User Secrets o `.env`, y obligatorias en
   `ComprobarConfiguracionObligatoria`, que además rechaza un usuario igual a `UsuarioAdmin` (sin espacios ni mayúsculas).
   - Se exigen siempre, también con el curso ya creado, porque la comprobación se hace antes de acceder a la BD, igual que las de
     la cuenta administradora.
   - Alternativas descartadas: una contraseña en el código (el repositorio es público) y no crear el alumno si faltan los valores,
     que dejaría la instalación sin cumplir R1 sin que nadie lo notara.
   - `.env.example` propone un correo de `example.com`, dominio reservado que no pertenece a nadie.
6. **Lectura.** `IRepositoryCurso` (`Application/Cursos/IRepositories`), sin seguimiento de cambios:
   - `ListarPorProfesorAsync(profesorId)`: solo sus cursos, con sus alumnos (RN2; la usará E04-HU01).
   - `ObtenerActivoDeAlumnoAsync(alumnoId)`: el curso sin finalizar en el que está y no es baja, o `null` (la usará E08-HU01).
   - `ExisteAlgunoAsync()` y `Add(curso)`, para la precarga.
   - Filtran por la persona, no por su rol: la autorización la ponen los requests de las historias que las usen.
7. **Claves de error** en `Textos` (es, ca): `CursoNombreNoValido` y `CursoAlumnoRepetido`. Ningún endpoint las devuelve todavía; las
   reutilizará E13.

No se propone ningún ADR: la decisión de negocio ya está en ADR-N-0026 y las técnicas siguen patrones existentes.

## Risks / Trade-offs

- [Un despliegue o un equipo de desarrollo sin las claves nuevas deja de arrancar] → El mensaje de arranque las nombra; se
  documentan en `.env.example` y `AGENTS.md` y se avisa en el PR.
- [En producción queda una cuenta de pruebas con una contraseña compartida] → No tiene ningún perfil, la contraseña es un secreto
  de cada instalación y el administrador puede cambiarla o desactivar la cuenta (RN1).
- [Cambiar la contraseña en la configuración después de la precarga no tiene efecto] → Igual que la cuenta administradora; se
  indica en el comentario de `.env.example`.
- [Dos instancias arrancan a la vez con la BD vacía] → El índice único de `Cursos` impide el duplicado: la segunda falla y, al
  reiniciarse, encuentra el curso.
- [Los tests que quitan perfiles a la cuenta inicial afectan a los del curso en la BD compartida] → Ese test le devuelve los dos
  perfiles al terminar, y los de la precarga desde cero usan una BD propia.

## Migration Plan

1. Informar las dos claves nuevas en cada entorno (`.env`, User Secrets, `.env.tests`) antes de desplegar.
2. Al arrancar se aplica la migración de las tablas y después la precarga, en una BD nueva o en una existente.
3. Rollback: la versión anterior ignora las tablas y las claves nuevas; la cuenta del alumno y el perfil de profesor permanecen.

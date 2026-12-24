# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("EF Core", "Arquitectura del servidor"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) ("Recursos y claves"),
[tests.md](../../../docs/dev-standards/tests.md) y las capas de [AGENTS.md](../../../AGENTS.md) ("Arquitectura"). Motivación y
alcance: `proposal.md`; requisitos: `specs/catalogo-de-verbos`.

## Context

- **Dominio.** El único agregado es `Usuario`. Los bloques base están en `Domain/Common` (`IAggregateRoot<T>`); el patrón de
  agregado con reglas que lanzan `ValidationException` está en `Cliente`, en la rama de referencia.
- **Arranque.** `Program.cs` llama a `InitializeDatabasesAsync()` antes de `app.Run()`: `DatabaseInitializer` aplica las
  migraciones pendientes de los dos contextos, cada una una sola vez.
- **Migraciones.** `PendingModelChangesWarning` está desactivado en `ConfiguracionPostgreSql`: EF no avisa si falta una migración.
- **Ficheros estáticos.** `MapStaticAssets` sirve `wwwroot` del host. No hay carpeta de imágenes.
- **Búsqueda sin acentos.** `TextoBusqueda.Contiene` (`Shared`) ya la resuelve en el cliente para las cuentas.
- **Consumidores futuros.** E04-HU01 elige entre los verbos activos; E04-HU03, E05 y E06-HU01 leen verbos concretos, también los
  que E12 desactive.

## Goals / Non-Goals

**Goals:** modelo y consultas que E04 a E08 usen sin cambiar las tablas; base de datos inicializada por las migraciones, sin
código de carga en el arranque.

**Non-Goals:** endpoint, servicio del cliente con caché o pantalla (E04-HU01); texto con el que se pinta una forma («las dos»,
«cualquiera»; E06-HU01); subida de imágenes, edición y eventos de dominio del catálogo (E12); comparación de respuestas (E05).

## Decisions

1. **Agregado `Verbo`** (`Domain/Verbos`, `IAggregateRoot<int>`).
   - `Infinitivo`, `PasadoSimple`, `Participio` (`FormaVerbal`), `Traducciones` (ordenadas), `Imagen` (nombre de
     fichero o `null`) y `Activo` (`true` al crearlo). El constructor lo valida todo. No hay
     métodos para modificarlo: los añade E12.
   - `FormaVerbal` es un value object: `Palabra`, `SegundaPalabra` (opcional) y `Tipo` (`TipoFormaVerbal`: `Unica`,
     `DosObligatorias`, `DosAlternativas`). El enum va en `Shared` porque lo usan el dominio y los DTO.
   - Reglas de RN1 (E12-HU02 RN1 a RN6, E12-HU03 RN1 a RN5): se recortan los espacios; cada palabra, solo letras sin acentos y
     hasta 50 caracteres; cada traducción, hasta 100, con letras, espacios, guiones, apóstrofos y el punto volado
     de la ela geminada (`·`). Un incumplimiento lanza `ValidationException` con la clave del recurso.
   - La precarga no pasa por el constructor (decisión 3): un test reconstruye con él cada verbo cargado para comprobar las reglas.
   - Alternativa descartada: guardar la forma como un texto (`was / were`). Obligaría a interpretarlo en E05 y E06.
2. **Tablas.** Dos, en `DbContext`:

   | Tabla | Columnas | Restricciones |
   |---|---|---|
   | `Verbos` | `idVerbo` (identity), por cada forma su palabra (50), segunda palabra (50, opcional) y tipo, `Imagen` (100, opcional), `Activo` | único en `lower()` de la palabra del infinitivo |
   | `VerbosTraducciones` | `idTraduccion` (identity), `idVerbo`, `Orden`, `Texto` (100) | FK a `Verbos` en cascada; único en (`idVerbo`, `lower("Texto")`) |

   - Las formas se mapean con `ComplexProperty` y las traducciones con `OwnsMany`. Los índices con `lower()` se escriben en SQL
     en la migración (backend.md, "Collation y búsquedas por texto").
   - El tipo de la forma se guarda como texto (`HasConversion<string>`), legible en la BD.
   - Las rondas tendrán una FK a `Verbos` (E04): por eso el `idVerbo` no cambia nunca al corregir.
3. **Carga con una migración de datos.** La migración `CargaInicialCatalogoVerbos`, posterior a la que crea las tablas, inserta el
   catálogo en SQL (`migrationBuilder.Sql`). EF la aplica una sola vez: después, la base de datos ya está inicializada y los
   arranques no cargan ni comprueban nada.
   - Inserta los verbos sin indicar `idVerbo` (lo asigna la secuencia, que queda bien para las altas de E12) y las traducciones
     con su `Orden`, buscando el verbo por el infinitivo. `Down` borra los verbos insertados.
   - Va en una transacción: si un dato incumple un índice, no se guarda nada y la app no arranca.
   - No sobrescribe nada más adelante, así que ya cumple lo que E12-HU01 R10 pedirá sobre los cambios del administrador.
   - Alternativas descartadas: un cargador que sincroniza un fichero en cada arranque (decisión del usuario: sin carga en el
     arranque) y `HasData` de EF, que mantiene el listado en el modelo y obliga a fijar los `idVerbo` a mano.
4. **Correcciones con otra migración de datos (R8, CA7).** Una migración ya publicada no se edita. Una corrección es una migración
   nueva que hace `UPDATE` del verbo, localizado por su infinitivo actual: el `idVerbo` no cambia, tampoco al corregir el
   infinitivo, y las rondas lo ven corregido. Solo toca `Verbos` y `VerbosTraducciones` (CA8). La regla se documenta en
   `backend.md`.
5. **Consultas.**
   - `IRepositoryVerbo` (`Application/Verbos/IRepositories`): `ListarActivosAsync` (orden alfabético del infinitivo) y
     `ListarPorIdsAsync` (activos o no). Solo lectura, sin seguimiento de cambios.
   - `ListarVerbosActivosQuery`, con `[AuthorizeActions(Rol.Profesor)]`, devuelve `List<VerboDTO>`: `Id`, las tres formas
     (`FormaVerbalDTO`), `Traducciones` en orden e `Imagen` (ruta relativa o `null`). Devuelve el listado completo: son poco más
     de un centenar de verbos y la búsqueda se hará en el cliente con `TextoBusqueda`, como en las cuentas.
   - `ListarPorIdsAsync` no tiene query propia: quién puede ver un verbo depende de la ronda, así que lo usarán los handlers de
     E04 a E07 con su autorización. Leer otro agregado no necesita evento de dominio (no lo modifica).
   - El mapeo a DTO queda en `Application/Verbos`, reutilizable por esos handlers.
6. **Imágenes como ficheros estáticos.** `IrregularVerbsWeb/wwwroot/imagenes/verbos/<infinitivo>.png`; el DTO da
   `imagenes/verbos/<fichero>`. Son de uso libre, así que se sirven sin sesión. Formato: PNG, 800 px de lado mayor y 200 KB como
   máximo, para que se carguen bien en el móvil. Un test comprueba que cada imagen indicada en la
   tabla existe, cumple los límites y no sobra ninguna.
   - Alternativa descartada: guardarlas en la BD. Tendría sentido con la subida desde la plataforma (E12-HU04), que decidirá su
     almacenamiento.
7. **Claves de error** en `Textos` (es, ca): `VerboFormaNoValida`, `VerboFormaPalabrasRepetidas`, `VerboTraduccionObligatoria`,
   `VerboTraduccionNoValida` y `VerboTraduccionRepetida`. Ningún endpoint las devuelve en este cambio;
   las reutilizará E12.

## Risks / Trade-offs

- [El listado no llega a tiempo] → Las tablas y las consultas se prueban con verbos creados por los tests. E04 puede avanzar, pero
  la historia no se cierra.
- [El SQL no pasa por las reglas del dominio] → Los índices impiden infinitivos y traducciones repetidos, y
  `CatalogoPrecargadoTests` comprueba las demás reglas con el constructor de `Verbo`.
- [Una corrección localiza el verbo por un infinitivo que no existe y no cambia nada] → Cada migración de corrección lleva su
  test.
- [Los tests de integración comparten la BD, que ya trae el catálogo real] → Usan infinitivos inventados y únicos, y no cuentan
  con un catálogo vacío.
- [Un PNG fotográfico de 800 px puede superar los 200 KB] → El test de imágenes lo detecta; se reduce el tamaño o la paleta.

## Migration Plan

1. Al desplegar, `DatabaseInitializer` aplica las dos migraciones: tablas y datos. Vale igual para una BD nueva y una en uso.
2. Las tablas y los datos van en migraciones separadas, así que lo primero puede integrarse sin el listado.
3. Rollback: la versión anterior ignora las tablas nuevas.

# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("EF Core", "Arquitectura del servidor"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) ("Recursos y claves"),
[tests.md](../../../docs/dev-standards/tests.md) y las capas de [AGENTS.md](../../../AGENTS.md) ("Arquitectura"). Motivación y
alcance: `proposal.md`; requisitos: `specs/catalogo-de-verbos`.

## Context

- **Dominio.** El único agregado es `Usuario`. Los bloques base están en `Domain/Common` (`IAggregateRoot<T>`); el patrón de
  agregado con reglas que lanzan `ValidationException` está en `Cliente`, en la rama de referencia.
- **Arranque.** `Program.cs` llama a `InitializeDatabasesAsync()` antes de `app.Run()`: `DatabaseInitializer` aplica las
  migraciones de los dos contextos. El seed de `OpenIddctWorker` (roles, clientes, administrador) va después, como servicio
  hospedado del host.
- **Migraciones.** `PendingModelChangesWarning` está desactivado en `ConfiguracionPostgreSql`: EF no avisa si falta una migración.
- **Ficheros estáticos.** `MapStaticAssets` sirve `wwwroot` del host. No hay carpeta de imágenes.
- **Búsqueda sin acentos.** `TextoBusqueda.Contiene` (`Shared`) ya la resuelve en el cliente para las cuentas.
- **Consumidores futuros.** E04-HU01 elige entre los verbos activos; E04-HU03, E05 y E06-HU01 leen verbos concretos, también los
  que E12 desactive.

## Goals / Non-Goals

**Goals:** modelo y consultas que E04 a E08 usen sin cambiar las tablas; carga repetible, revisable por una persona de negocio y
comprobable con tests sin tener el listado definitivo.

**Non-Goals:** endpoint, servicio del cliente con caché o pantalla (E04-HU01); texto con el que se pinta una forma («las dos»,
«cualquiera»; E06-HU01); subida de imágenes, edición y eventos de dominio del catálogo (E12); comparación de respuestas (E05).

## Decisions

1. **Agregado `Verbo`** (`Domain/Verbos`, `IAggregateRoot<int>`).
   - `Codigo`, `Infinitivo`, `PasadoSimple`, `Participio` (`FormaVerbal`), `Traducciones` (ordenadas), `Imagen` (nombre de
     fichero o `null`) y `Activo` (`true` al crearlo). El constructor y `Corregir(...)` validan todo antes de asignar.
   - `FormaVerbal` es un value object: `Palabra`, `SegundaPalabra` (opcional) y `Tipo` (`TipoFormaVerbal`: `Unica`,
     `DosObligatorias`, `DosAlternativas`). El enum va en `Shared` porque lo usan el dominio y los DTO.
   - Reglas de RN1 (E12-HU02 RN1 a RN6, E12-HU03 RN1 a RN5): se recortan los espacios; cada palabra, solo letras sin acentos y
     hasta 50 caracteres; cada traducción, hasta 100, con letras, espacios, guiones y apóstrofos. Un incumplimiento lanza
     `ValidationException` con la clave del recurso.
   - Alternativa descartada: guardar la forma como un texto (`was / were`). Obligaría a interpretarlo en E05 y E06.
2. **Tablas.** Dos, en `DbContext`:

   | Tabla | Columnas | Restricciones |
   |---|---|---|
   | `Verbos` | `idVerbo` (identity), `Codigo` (50, opcional), por cada forma su palabra (50), segunda palabra (50, opcional) y tipo, `Imagen` (100, opcional), `Activo` | único en `Codigo`; único en `lower()` de la palabra del infinitivo |
   | `VerbosTraducciones` | `idTraduccion` (identity), `idVerbo`, `Orden`, `Texto` (100) | FK a `Verbos` en cascada; único en (`idVerbo`, `lower("Texto")`) |

   - Las formas se mapean con `ComplexProperty` y las traducciones con `OwnsMany`. Los índices con `lower()` se escriben en SQL
     en la migración (backend.md, "Collation y búsquedas por texto").
   - El tipo de la forma se guarda como texto (`HasConversion<string>`), legible en la BD.
   - Las rondas tendrán una FK a `Verbos` (E04): por eso el `idVerbo` no cambia nunca al corregir.
3. **`Codigo` estable como identidad de la precarga.** Cada verbo del fichero lleva un código que no cambia (al principio, su
   infinitivo). La carga empareja por él, así que corregir una errata del infinitivo actualiza el verbo en lugar de crear otro
   (CA7). Es opcional en la tabla porque los verbos que dé de alta el administrador (E12) no lo tendrán.
   - Alternativa descartada: emparejar por el infinitivo, que es justo un dato que puede traer una errata.
4. **Carga desde un fichero JSON al arrancar. _Propuesta de ADR técnico_** (sin registrar): «El catálogo precargado se carga al
   arrancar desde un fichero de datos versionado».
   - `Infrastructure/Persistence/Catalogo/catalogo-verbos.json` (recurso embebido) y `CargadorCatalogoVerbos`, al que llama
     `DatabaseInitializer` después de las migraciones de `DbContext`. Al terminar antes de `app.Run()`, ninguna petición ve el
     catálogo a medias.
   - Formato de cada verbo:
     ```json
     { "codigo": "be", "infinitivo": "be",
       "pasadoSimple": { "palabras": ["was", "were"], "tipo": "DosObligatorias" },
       "participio": "been", "traducciones": ["ser", "estar", "ésser"], "imagen": "be.webp" }
     ```
     Una forma de una sola palabra se escribe como texto. `imagen` se omite si no tiene.
   - El cargador recibe el contenido por parámetro (el arranque le pasa el recurso embebido), para probarlo con listados propios.
   - Primero valida el listado entero (reglas del dominio, códigos e infinitivos repetidos). Después, por código: crea los que
     faltan, llama a `Corregir` en los que difieren y no toca los iguales. Un solo `SaveChangesAsync`: todo o nada.
   - No cambia `Activo` de un verbo existente ni borra los que ya no están en el fichero (puede haber rondas con ellos): deja un
     aviso en el log.
   - Un listado no válido **impide arrancar**, con un mensaje que indica el código del verbo y la regla. Es un error de la
     versión, y los tests lo detectan antes.
   - Alternativas descartadas: `HasData` de EF, porque cada corrección exige una migración, el listado queda en código difícil de
     revisar por negocio y, con el aviso de cambios pendientes desactivado, una migración olvidada pasaría inadvertida; e
     `INSERT` en una migración, por lo mismo y porque no pasa por las reglas del dominio.
5. **Consultas.**
   - `IRepositoryVerbo` (`Application/Verbos/IRepositories`): `ListarActivosAsync` (orden alfabético del infinitivo) y
     `ListarPorIdsAsync` (activos o no). Solo lectura, sin seguimiento de cambios.
   - `ListarVerbosActivosQuery`, con `[AuthorizeActions(Rol.Profesor)]`, devuelve `List<VerboDTO>`: `Id`, las tres formas
     (`FormaVerbalDTO`), `Traducciones` en orden e `Imagen` (ruta relativa o `null`). Devuelve el listado completo: son poco más
     de un centenar de verbos y la búsqueda se hará en el cliente con `TextoBusqueda`, como en las cuentas.
   - `ListarPorIdsAsync` no tiene query propia: quién puede ver un verbo depende de la ronda, así que lo usarán los handlers de
     E04 a E07 con su autorización. Leer otro agregado no necesita evento de dominio (no lo modifica).
   - El mapeo a DTO queda en `Application/Verbos`, reutilizable por esos handlers.
6. **Imágenes como ficheros estáticos.** `IrregularVerbsWeb/wwwroot/imagenes/verbos/<codigo>.webp`; el DTO da
   `imagenes/verbos/<fichero>`. Son de uso libre, así que se sirven sin sesión. Formato: WebP, 800 px de lado mayor y 200 KB como
   máximo, para que se carguen bien en el móvil. Un test comprueba que cada imagen del JSON existe, cumple los límites y no
   sobra ninguna.
   - Alternativa descartada: guardarlas en la BD. Tendría sentido con la subida desde la plataforma (E12-HU04), que decidirá su
     almacenamiento.
7. **Claves de error** en `Textos` (es, ca): `VerboFormaNoValida`, `VerboFormaPalabrasRepetidas`, `VerboTraduccionObligatoria`,
   `VerboTraduccionNoValida`, `VerboTraduccionRepetida` y `VerboInfinitivoRepetido`. Ningún endpoint las devuelve en este cambio;
   las reutilizará E12.

## Risks / Trade-offs

- [El listado no llega a tiempo] → El fichero empieza como `[]` y todo lo demás se prueba con listados de prueba. E04 puede
  avanzar, pero la historia no se cierra.
- [La ela geminada (`col·locar`, `cancel·lar`) no está entre los signos que admite E12-HU02 RN4] → Es un hueco funcional: ver
  "Open Questions".
- [Un código cambiado por error crea un verbo duplicado] → Si el infinitivo es el mismo, el índice único lo rechaza y la app no
  arranca. El fichero no admite comentarios, así que la regla se documenta en `backend.md`.
- [Cuando el administrador pueda editar (E12-HU01 R10), la carga sobrescribiría sus cambios] → E12 tendrá que limitar la carga a
  instalaciones nuevas. Está acotado a `CargadorCatalogoVerbos`.
- [Dos instancias arrancan a la vez con la BD vacía] → Los índices únicos impiden duplicados; una fallaría y arrancaría al
  reintentarlo. Se asume: el despliegue es de un único contenedor (ADR-T-0001).

## Migration Plan

1. La migración `CatalogoVerbos` solo crea tablas; se aplica al arrancar.
2. La carga se ejecuta a continuación en cada arranque.
3. Rollback: la versión anterior ignora las tablas nuevas. Volver a una versión con otro listado vuelve a dejar los verbos como
   los trae esa versión.

## Open Questions

- **Ela geminada en las traducciones.** ¿Se admite el punt volat (`·`)? E12-HU02 RN4 no lo menciona. Se propone admitirlo, por
  ser parte de la ortografía catalana, y anotarlo en la historia. No cambia las tareas: solo un carácter de la validación, que hay
  que confirmar antes de la tarea 1.2.

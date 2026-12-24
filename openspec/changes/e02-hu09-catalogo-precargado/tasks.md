# Tasks

Historia: E02-HU09. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md) y
[AGENTS.md](../../../AGENTS.md). Los cambios en `docs/` y `AGENTS.md` se proponen y se aplican con la confirmación del usuario.
La API no cambia: no se sube `VersionCliente.Actual` ni `Version`.

Las tareas 4.1 y 5.2 están **bloqueadas** hasta que el responsable de producto aporte el listado y las imágenes (RN2).

## 1. Dominio (AGENTS.md "Arquitectura", localizacion.md "Recursos y claves")

- [x] 1.1 `CombinacionPalabras` y `CampoVerbo` en `IrregularVerbs.Shared` y `FormaVerbo` en `Domain/Verbos` con sus reglas (design, decisión 1). Verificación: unit tests `FormaVerboTests` — una palabra, dos obligatorias, dos alternativas, segunda palabra ausente o sobrante según la combinación, palabras iguales con distintas mayúsculas, acentos, números, más de 50 caracteres, recorte de espacios.
- [x] 1.2 Agregado `Verbo` (decisión 1). Verificación: unit tests `VerboTests` — activo al crearse, la primera traducción es la principal y ninguna otra lo es, `TraduccionPrincipal` sin ninguna marcada (CA10) y con varias marcadas (CA11), sin traducciones, traducción repetida con otras mayúsculas o espacios, caracteres admitidos («adonar-se», «posar-se d'acord», «col·locar») y no admitidos, más de 100 caracteres.
- [x] 1.3 Claves de error de la decisión 7 en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 2. Tablas (backend.md "EF Core")

- [x] 2.1 Configuración de `Verbo`, `FormaVerbo` y `TraduccionVerbo` en `Persistence/DBContext/EntitiesConfiguration`, `DbSet` en `DbContext` y migración `CatalogoVerbos` con los índices de `lower()` en SQL, el índice único filtrado de `EsPrincipal` y el `CHECK` de `Combinacion` (decisión 2). Verificación: test de integración `Verbos/PersistenciaVerbosTests` — guarda y lee un verbo con los tres tipos de forma y sus traducciones, con la principal marcada; la BD rechaza un infinitivo repetido con otras mayúsculas, una traducción repetida y una segunda traducción principal en el mismo verbo; al corregir los datos de un verbo por SQL, también su infinitivo, `ListarPorIdsAsync` lo devuelve corregido con el mismo id (CA7; se completa con 3.1).
- [x] 2.2 Proponer al usuario el cambio de `backend.md` (tabla de contextos: el catálogo en `DbContext`) y de `AGENTS.md` (entidades de `IrregularVerbs.Domain`). Verificación: diff aprobado por el usuario.

## 3. Consultas (backend.md "Arquitectura del servidor")

- [x] 3.1 `IRepositoryVerbo` y `RepositoryVerbo`, registrado en `AddInfraestructure` (decisión 5). Verificación: tests de integración `Verbos/RepositoryVerboTests` — `ListarActivosAsync` excluye los inactivos y ordena por infinitivo; `ListarPorIdsAsync` incluye los inactivos e ignora los id inexistentes; un verbo sin ninguna traducción marcada (quitando la marca por SQL) devuelve como principal la de menor `Id` (CA10).
- [x] 3.2 `VerboDTO`, `FormaVerboDTO` y `TraduccionVerboDTO` en `IrregularVerbs.DTO/Verbos`, y su mapeo en `Application/Verbos`. Verificación: unit tests del mapeo — tipos de forma, una sola traducción con `EsPrincipal` también si no hay ninguna marcada o hay varias (CA10, CA11), ruta de la imagen y `null` sin imagen (CA9).
- [x] 3.3 `ListarVerbosActivosQuery` con `[AuthorizeActions(Rol.Profesor)]`. Verificación: unit test del handler; `CoberturaAutorizacionTests` y `ConvencionesAutorizacionTests` en verde; test de integración que la deniega a una cuenta sin el perfil de profesor.

## 4. Seed de carga del catálogo (backend.md "EF Core", tests.md)

- [ ] 4.1 **Bloqueada (listado del responsable de producto).** Migración de datos `CargaInicialCatalogoVerbos` (decisión 3): verbos con sus formas de dos palabras indicadas y traducciones en castellano y catalán, la castellana marcada como principal (`EsPrincipal`). Verificación: test de integración `Verbos/CatalogoPrecargadoTests` sobre la BD recién migrada — están todos los verbos del listado y activos (CA1), *be* y *learn* (CA2), *swim* con «nadar» como principal (CA6), exactamente una principal por verbo (R7), y cada verbo se reconstruye con el constructor de `Verbo` sin errores (RN1); la app arranca dos veces sobre la misma BD y el catálogo no cambia (R8); revisión del listado cargado por el responsable de producto (RN2).
- [x] 4.2 Proponer al usuario el cambio de `backend.md`: el catálogo se carga y se corrige con migraciones de datos, nunca editando una ya publicada (decisiones 3 y 4). Verificación: diff aprobado por el usuario. Resultado: el usuario decide no incluirlo en `backend.md`; la regla queda en las decisiones 3 y 4 del diseño.

## 5. Imágenes (design, decisión 6)

- [x] 5.1 Carpeta `wwwroot/imagenes/verbos` y test de integración `Verbos/ImagenesCatalogoTests`: cada `Imagen` de la tabla existe, es PNG y cumple los límites (800 px de lado mayor, 200 KB), y no hay ficheros sin verbo. Verificación: el test pasa sin imágenes y falla al añadir un fichero sin verbo.
- [ ] 5.2 **Bloqueada (imágenes del responsable de producto; requiere 4.1).** Incorporar los PNG e informar `Imagen`: en la migración de 4.1 si todavía no se ha integrado en `main`; si no, en una migración de datos nueva. Verificación: `ImagenesCatalogoTests` en verde; con la app en marcha, la ruta de una imagen responde 200 sin sesión y un verbo sin imagen se obtiene con `Imagen = null` (CA9).

## 6. Comprobación de conjunto

- [ ] 6.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` (incluye `ReferenciasProyectosTests`) y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- CA1, CA2, CA6 y CA9 a CA11 se comprueban en pantalla con E04-HU01 y E06-HU01; CA7, con E04; CA8, con E07 (ver "Fuera de alcance" en `proposal.md`).
- Validación humana: la historia pasa a `Implementada` a mano antes de archivar, con el listado ya cargado.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y sugerencia de `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

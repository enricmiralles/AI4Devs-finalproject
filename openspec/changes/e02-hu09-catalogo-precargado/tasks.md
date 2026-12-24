# Tasks

Historia: E02-HU09. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md) y
[AGENTS.md](../../../AGENTS.md). Los cambios en `docs/` y `AGENTS.md` se proponen y se aplican con la confirmación del usuario.
La API no cambia: no se sube `VersionCliente.Actual` ni `Version`.

Las tareas 4.3 y 5.2 están **bloqueadas** hasta que el responsable de producto aporte el listado y las imágenes (RN2).

## 1. Dominio (AGENTS.md "Arquitectura", localizacion.md "Recursos y claves")

- [ ] 1.1 `TipoFormaVerbal` en `IrregularVerbs.Shared` y `FormaVerbal` en `Domain/Verbos` con sus reglas (design, decisión 1). Verificación: unit tests `FormaVerbalTests` — una palabra, dos obligatorias, dos alternativas, segunda palabra ausente o sobrante según el tipo, palabras iguales con distintas mayúsculas, acentos, números, más de 50 caracteres, recorte de espacios.
- [ ] 1.2 Agregado `Verbo` con `Corregir` (decisión 1), después de confirmar si se admite la ela geminada (design, "Open Questions"). Verificación: unit tests `VerboTests` — activo al crearse, orden de las traducciones, sin traducciones, traducción repetida con otras mayúsculas o espacios, caracteres admitidos («adonar-se», «posar-se d'acord»), más de 100 caracteres, `Corregir` no cambia nada si un dato no es válido ni toca `Activo`.
- [ ] 1.3 Claves de error de la decisión 7 en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 2. Tablas (backend.md "EF Core")

- [ ] 2.1 Configuración de `Verbo` en `Persistence/DBContext/EntitiesConfiguration`, `DbSet` en `DbContext` y migración `CatalogoVerbos` con los índices de `lower()` en SQL (decisión 2). Verificación: test de integración `Verbos/PersistenciaVerbosTests` — guarda y lee un verbo con los tres tipos de forma y sus traducciones en orden; la BD rechaza un infinitivo repetido con otras mayúsculas, un código repetido y una traducción repetida en el mismo verbo.
- [ ] 2.2 Proponer al usuario el cambio de `backend.md` (tabla de contextos: el catálogo en `DbContext`) y de `AGENTS.md` (entidades de `IrregularVerbs.Domain`). Verificación: diff aprobado por el usuario.

## 3. Consultas (backend.md "Arquitectura del servidor")

- [ ] 3.1 `IRepositoryVerbo` y `RepositoryVerbo`, registrado en `AddInfraestructure` (decisión 5). Verificación: tests de integración `Verbos/RepositoryVerboTests` — `ListarActivosAsync` excluye los inactivos y ordena por infinitivo; `ListarPorIdsAsync` incluye los inactivos e ignora los id inexistentes.
- [ ] 3.2 `VerboDTO` y `FormaVerbalDTO` en `IrregularVerbs.DTO/Verbos`, y su mapeo en `Application/Verbos`. Verificación: unit tests del mapeo — tipos de forma, traducciones en orden, ruta de la imagen y `null` sin imagen (CA9).
- [ ] 3.3 `ListarVerbosActivosQuery` con `[AuthorizeActions(Rol.Profesor)]`. Verificación: unit test del handler; `CoberturaAutorizacionTests` y `ConvencionesAutorizacionTests` en verde; test de integración que la deniega a una cuenta sin el perfil de profesor.

## 4. Seed de carga del catálogo (backend.md "EF Core", tests.md)

- [ ] 4.1 `CargadorCatalogoVerbos` con el formato JSON de la decisión 4 y `catalogo-verbos.json` embebido, de momento `[]`. Verificación: tests de integración `Verbos/CargadorCatalogoVerbosTests` con listados propios y códigos únicos — carga inicial; segunda carga igual sin cambios; corrección de formas, traducciones, imagen e infinitivo con el mismo `idVerbo` (CA7); verbo ausente del listado que se conserva; `Activo` no cambia; listado no válido (cada escenario de RN1) que no guarda nada e indica el código y la regla.
- [ ] 4.2 Llamada desde `DatabaseInitializer` tras las migraciones de `DbContext`. Verificación: la app arranca con `docker compose up -d --build --wait` sobre una BD vacía y otra vez sobre la misma BD; los tests de integración existentes siguen en verde.
- [ ] 4.3 **Bloqueada (listado del responsable de producto).** Crear el seed: pasar el listado aportado a `catalogo-verbos.json`, con las formas de dos palabras indicadas, traducciones en castellano y catalán y la castellana primero. Verificación: test de integración `Verbos/CatalogoPrecargadoTests` sobre una instalación nueva — están todos los verbos del listado y activos (CA1), *be* y *learn* (CA2), *swim* con «nadar» primero (CA6); revisión del fichero por el responsable de producto (RN2).
- [ ] 4.4 Proponer al usuario el cambio de `backend.md` (carga del catálogo al arrancar, formato del fichero, el código de un verbo no cambia nunca) y el ADR técnico de la decisión 4. Verificación: diff aprobado por el usuario; el ADR solo se registra si lo confirma.

## 5. Imágenes (design, decisión 6)

- [ ] 5.1 Carpeta `wwwroot/imagenes/verbos` y test `Verbos/ImagenesCatalogoTests`: cada `imagen` del JSON existe, es WebP y cumple los límites de tamaño, y no hay ficheros sin verbo. Verificación: el test pasa con el listado vacío y falla al añadir un fichero sin verbo.
- [ ] 5.2 **Bloqueada (imágenes del responsable de producto; requiere 4.3).** Incorporar las imágenes con el nombre de su verbo e informar `imagen` en el JSON. Verificación: `ImagenesCatalogoTests` en verde; con la app en marcha, la ruta de una imagen responde 200 sin sesión y un verbo sin imagen se obtiene con `Imagen = null` (CA9).

## 6. Comprobación de conjunto

- [ ] 6.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` (incluye `ReferenciasProyectosTests`) y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- CA1, CA2, CA6 y CA9 se comprueban en pantalla con E04-HU01 y E06-HU01; CA7, con E04; CA8, con E07 (ver "Fuera de alcance" en `proposal.md`).
- Validación humana: la historia pasa a `Implementada` a mano antes de archivar, con el listado ya cargado.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y sugerencia de `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

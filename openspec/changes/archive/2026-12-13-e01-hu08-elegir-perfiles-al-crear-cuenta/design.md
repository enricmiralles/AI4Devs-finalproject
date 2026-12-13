# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Administración de usuarios y roles",
CQRS, transacciones), [api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO, validación, "Versión del
cliente"), [frontend.md](../../../docs/dev-standards/frontend.md) (formularios en modal),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md).
Motivación y alcance: `proposal.md`; requisitos: `specs/alta-de-cuentas` y `specs/perfiles-de-cuenta`.

## Context

- **Catálogo de roles.** `IrregularVerbs.Shared.Rol` solo tiene `Administrador`. Todo lo demás sale del enum
  (`RolesPlataforma.Todos`): el seed de roles de Identity (`OpenIddctWorker`), la política de cada rol
  (`AddPoliticasPlataforma`), `RolesDisponibles` del listado (columna de roles y filtro por rol, con «Sin rol») y el modal
  «Roles» (`ActualizarRolesUsuarioCommand`, `RolesConocidos`). Añadir un rol es un valor del enum más la clave `Rol<Nombre>`
  en `Textos` (es, ca y `Textos.Designer.cs`); `RecursoTextosTests` comprueba las claves.
- **Alta.** `CrearUsuarioCommand` (`[AuthorizeActions(Rol.Administrador)]`) crea la cuenta con `UserManager.CreateAsync`
  dentro de `TransactionPipeline` y envía los correos dentro de la transacción. Ya rechaza un correo con cuenta
  (`UsuarioEmailEnUso`) sin excepción por perfiles: el comportamiento de R7 ya existe y solo hay que fijarlo con tests.
- **Roles en la sesión.** La cookie y el access token llevan los roles de la cuenta al iniciar sesión; `GET /api/mi-cuenta`
  (`MiCuentaDTO.Roles`) los devuelve. Hoy no hay ninguna opción de profesor (llegan en E03): CA4 se comprueba con los roles de
  la sesión y la política `Profesor`.

## Goals / Non-Goals

**Goals:** perfil `Profesor` en el catálogo; elegir perfiles en el alta y crearlos en la misma transacción; fijar con tests
que un correo con cuenta no cambia nada aunque se elijan perfiles.

**Non-Goals:** cambiar perfiles de una cuenta existente, cerrar sesiones al cambiarlos y ajustar el modal «Roles» (E01-HU09,
E01-HU18); opciones o páginas de profesor (E03).

## Decisions

1. **El perfil de profesor es un rol de Identity (`Rol.Profesor`).** Reutiliza el catálogo, el seed, las políticas, el
   listado y el filtro sin código nuevo. En la interfaz se sigue llamando «perfil».
   - Alternativa descartada: un campo propio en `Usuario` — duplicaría lo que ya hacen los roles y no tendría política.
2. **`CrearUsuarioRequest.Roles` (`List<string>`, vacía por defecto).** El alta recibe los nombres de los roles elegidos.
   `CrearUsuarioCommand` los normaliza como `ActualizarRolesUsuarioCommand` (nombre canónico sin distinguir mayúsculas,
   duplicados fuera) y rechaza uno desconocido con `RolDesconocido` **antes de crear la cuenta**. Tras crearla, los asigna con
   `AddToRolesAsync` dentro de la misma transacción: si falla la asignación o un envío de correo, no queda nada.
   - La comprobación del correo existente se mantiene antes de todo, así que con un correo con cuenta no se toca ningún rol.
   - La normalización se extrae a un helper común de `AdministracionUsuarios` para no duplicarla entre los dos commands.
3. **Compatibilidad de la API.** La lista es opcional: un cliente anterior que no la envía crea la cuenta sin perfiles, como
   hasta ahora, así que no hace falta retirar la versión del cliente vigente (`20261213`). Si el cliente WebAssembly cambia
   en el mismo despliegue, se sigue el procedimiento de "Versión del cliente" de api-cliente.md con una sola subida en la rama.
4. **Modal de alta.** Un `InputCheckbox`/casilla por cada valor de `RolesDisponibles` (ya en `UsuariosAdministracionDTO`),
   con su texto `Rol<Nombre>`, enlazada a `formulario.Roles`. La forma de alta (invitación o contraseña permanente) no
   cambia: la invitación sigue saliendo solo con envío de correo (RN6).
5. **CA4 y CA8.** No hay que hacer nada nuevo: los roles se leen al iniciar sesión, y el orden de comprobaciones de
   `LoginHandler` (cuenta inactiva, correo sin confirmar, bloqueo) no depende de los roles.

No se propone ningún ADR: son decisiones de implementación del catálogo de roles que ya existe.

## Risks / Trade-offs

- [Al añadir `Rol.Profesor`, el modal «Roles» lo ofrece ya, sin cerrar sesiones] → aceptado hasta E01-HU09, que se implementa
  a continuación en la misma rama y ajusta ese modal.
- [Un administrador puede crear otro administrador desde el alta] → es lo que pide la historia (R1); el alta ya exige el rol
  de administrador.
- [La política `Profesor` existe sin ninguna página que la use] → la usarán E03 y siguientes; `ConvencionesAutorizacionTests`
  no exige que se use.

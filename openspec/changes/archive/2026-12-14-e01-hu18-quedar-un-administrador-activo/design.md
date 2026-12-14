# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Arquitectura del servidor",
"Administración de usuarios y roles → Roles") y [tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance:
`proposal.md`; requisitos: `specs/perfiles-de-cuenta`.

## Context

`ActualizarRolesUsuarioCommand` fija el conjunto de roles: calcula `aAsignar` y `aRetirar`, rechaza que el actor se retire
`Administrador` a sí mismo (`RolAdministradorPropio`), escribe con `UserManager` y renueva el sello si cambia algo. Corre en la
transacción de `TransactionPipeline` con el aislamiento por defecto (`Read Committed`).

## Decisions

1. **Comprobación con la BD.** Si `aRetirar` contiene `Administrador`, antes de escribir se lee `GetUsersInRoleAsync(Administrador)`
   y se exige al menos una cuenta distinta de la que se modifica con `Usuario.Activa`. Si no, `SinAdministradorActivo` y no se
   escribe nada. Va después de `RolAdministradorPropio`, que sigue siendo el rechazo propio de ese caso. «Activo» es la situación
   de cuenta `Activa` (no desactivada); no se mira el bloqueo temporal ni la confirmación del correo.
2. **Aislamiento `Serializable` en este command** (`[TransactionLevel(Level = TransactionLevel.Serializable)]`). La lectura de
   los administradores y la escritura del rol forman una comprobación-y-escritura: con `Read Committed`, dos retiradas
   simultáneas leen cada una que la otra cuenta sigue siendo administradora y las dos escriben. Con `Serializable`, PostgreSQL
   hace fallar una (`40001`).
3. **El fallo de serialización sale como conflicto, no como 500.** `FiltroErroresApi.EsTimeoutOInterbloqueo` ya traduce el
   interbloqueo y los timeouts a `SQL_Error_Timeout` («…ha entrado en conflicto con otra. Inténtalo de nuevo.»); se añade
   `PostgresErrorCodes.SerializationFailure` a esa condición.
4. **Fuera de alcance deliberado:** exigir en cada petición que quien actúa sigue siendo administrador según la BD. La comprobación
   de la decisión 1 ya impide dejar la plataforma sin administrador activo; que un administrador recién desposeído conserve
   durante un minuto sus permisos es la propiedad de «Revocación de sesiones» (`autenticacion.md`).

## Risks / Trade-offs

- **Conflicto visible.** Con peticiones simultáneas una falla y hay que repetirla; es el comportamiento esperado de `Serializable`
  y solo ocurre con dos retiradas a la vez.
- **Propuesta de ADR: ninguna.**

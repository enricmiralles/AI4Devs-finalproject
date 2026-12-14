# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Arquitectura del servidor",
"Administración de usuarios y roles") y [tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`;
requisitos: `specs/estado-de-cuentas`.

## Decisions

1. **Comprobación común.** `CuentaAdministrada.ComprobarQuedaAdministradorActivoAsync(userManager, cuenta)` lee
   `GetUsersInRoleAsync(Administrador)` y exige una cuenta distinta de `cuenta` con `Activa`; si no, `SinAdministradorActivo`.
   `ActualizarRolesUsuarioCommand` la llama al retirar `Administrador` (sin cambios de comportamiento) y
   `DesactivarUsuarioCommand` al desactivar una cuenta que es administradora y está activa.
2. **Mismo aislamiento en las dos vías.** `DesactivarUsuarioCommand` lleva `[TransactionLevel(Level = TransactionLevel.Serializable)]`,
   como `ActualizarRolesUsuarioCommand`. PostgreSQL solo detecta los conflictos de lectura-escritura entre transacciones
   serializables; con una vía en `Read Committed`, una desactivación y una retirada simultáneas podían dejar la plataforma sin
   administrador. El fallo de serialización sale como `SQL_Error_Timeout` (ya traducido en `FiltroErroresApi`).
3. **Idempotencia.** Desactivar una cuenta ya inactiva, o que no es administradora, no consulta nada.
4. **Texto del error.** `SinAdministradorActivo` pasa a un texto general, válido para las dos acciones.

## Risks / Trade-offs

- Las desactivaciones también pueden fallar por conflicto de serialización (`SQL_Error_Timeout`, repetible) si coinciden con
  otra operación serializable sobre administradores.
- **Propuesta de ADR: ninguna.**

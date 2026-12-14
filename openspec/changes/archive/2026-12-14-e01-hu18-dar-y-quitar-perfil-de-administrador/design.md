# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Administración de usuarios y roles → Roles"),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de sesiones") y
[tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`; requisitos:
`specs/perfiles-de-cuenta`.

## Context

Contrastado con el código (sin cambios en producción previstos):

| Requisito | Dónde se cumple hoy |
|---|---|
| R1, R2, RN4, RN6 | `ActualizarRolesUsuarioCommand` fija el conjunto de roles de cualquier cuenta (`Rol.Administrador` y `Rol.Profesor` son independientes); no mira la situación de la cuenta. |
| R4, R5 | Si cambia algún rol, `UpdateSecurityStampAsync` (revocación de sesiones: refresh tokens al instante, cookie en ≤ 1 minuto). Sin cambios no toca nada. |
| R6 | El command no envía correo. |
| RN1, RN2 | `RolAdministradorPropio` en el command (servidor) y `RolesUsuarioModal` con el interruptor marcado y desactivado en la cuenta propia; `DesactivarUsuarioCommand` rechaza la propia (E01-HU13, `estado-de-cuentas`). |
| RN3, CA6 | `OpenIddctWorker` solo crea el administrador inicial si no existe y no lo modifica si ya existe: no vuelve a promoverlo al reiniciar. |
| R7, CA7 | Las acciones de E01-HU09, E01-HU13, E01-HU14 y E01-HU15 se aplican a cualquier cuenta; solo la cuenta propia se excluye (E01-HU14 RN6, E01-HU15 RN6). |
| R3, CA8 | `Usuarios.razor` filtra por cualquier rol de `RolesDisponibles` y el listado trae los roles de cada cuenta. |
| RN5 | `[AuthorizeActions(Rol.Administrador)]` en el command; 403 sin el rol. |

## Goals / Non-Goals

**Goals:** recoger el comportamiento en la spec viva y cubrirlo con tests; detectar si algún escenario de la historia no se
cumple.

**Non-Goals:** cualquier cambio de comportamiento, de API o de pantalla; niveles de administrador (ADR-N-0015).

## Decisions

1. **Sin código de producción previsto.** Si al escribir un test un escenario falla, se corrige en el mismo cambio, se anota en
   `tasks.md` y se actualiza este diseño. No se inventa un requisito.
2. **Spec como delta `ADDED` de `perfiles-de-cuenta`**, no capacidad nueva: la spec ya trata del cambio de perfiles y anuncia
   E01-HU18. Los escenarios que ya recogen otras specs (desactivar a otro administrador en `estado-de-cuentas`, edición en
   `datos-de-cuentas`) se enlazan en el requisito «Gestionar a otro administrador» sin repetir sus reglas.
3. **Tests donde falten.** Unit de `ActualizarRolesUsuarioCommand` (reglas) e integración (sesiones, listado, administrador
   inicial, 403); el filtro del listado (CA8) y el interruptor desactivado (CA4) son del cliente, sin proyecto de unit tests
   (tests.md): se comprueban a mano en `dotnet run`.

## Risks / Trade-offs

- **CA6 tras un reinicio.** Se apoya en que el seed no toque una cuenta existente; un test de integración con
  `factory.WithWebHostBuilder` lo fija para que un cambio futuro del seed no lo rompa sin avisar.
- **Propuesta de ADR: ninguna.** Es una verificación de comportamiento ya decidido (ADR-N-0015).

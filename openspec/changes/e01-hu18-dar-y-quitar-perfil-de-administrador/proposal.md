# Proposal

> Historia de origen: [E01-HU18 — Dar y quitar el perfil de administrador](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU18-dar-y-quitar-perfil-de-administrador.md).
> La historia está `Validada` (2026-12-14).

## Why

Casi todo lo que pide la historia ya funciona: `ActualizarRolesUsuarioCommand` da y quita cualquier rol, también `Administrador`,
rechaza que alguien se lo quite a sí mismo, renueva el sello solo si cambia algo y `RolesUsuarioModal` deja el interruptor de
administrador marcado y desactivado en la cuenta propia. Lo que falta es que ese comportamiento esté **recogido en la spec viva**
(`perfiles-de-cuenta` solo describe el perfil de profesor) y cubierto con tests, para que el PR se pueda contrastar. Es un
cambio de verificación: no se espera código de producción nuevo; si al escribir los tests aparece una diferencia con la historia,
se corrige y se anota.

## What Changes

- **Spec**: requisitos y escenarios del perfil de administrador en `perfiles-de-cuenta`: darlo a una cuenta existente (R1, R4,
  R6, RN4, RN6; CA1, CA2), quitarlo a otro administrador, también al inicial (R2, R5, RN3; CA3, CA6), no poder quitárselo uno
  mismo ni desactivarse (RN1, RN2; CA4), gestionar a otro administrador como a cualquier cuenta (R7; CA5, CA7), listado y filtro
  (R3; CA8) y que solo un administrador lo hace (RN5).
- **Tests**: unit de `ActualizarRolesUsuarioCommand` y de integración (`Usuarios/PerfilesCuentaApiTests`,
  `Usuarios/RolesUsuarioApiTests`) para cada escenario que hoy no esté cubierto, incluido que el administrador inicial no tiene
  protección (el seed no lo vuelve a promover al reiniciar).
- Ya implementado y sin cambios: el alta con el perfil elegido (E01-HU08, spec `alta-de-cuentas`), el cambio de perfiles del
  profesor (E01-HU09, esta misma spec), desactivar, reactivar y desbloquear (E01-HU13, spec `estado-de-cuentas`), la edición
  (E01-HU14, `datos-de-cuentas`) y la gestión de la contraseña (E01-HU15, en su propio cambio).

## Capabilities

### New Capabilities
- Ninguna.

### Modified Capabilities
- `perfiles-de-cuenta`: se añaden los requisitos del perfil de administrador (darlo, quitarlo, propio, otro administrador,
  listado y filtro, quién puede). Los existentes no cambian; la spec ya anuncia que E01-HU18 añadirá este cambio de perfiles.

## Impact

- **Aplicación, DTO, API y cliente**: sin cambios previstos (`ActualizarRolesUsuarioCommand`, `PUT /api/usuarios/{id}/roles`,
  `RolesUsuarioModal`, `Usuarios.razor`). No cambia la API: no se sube `VersionCliente.Actual`.
- **Idioma**: sin claves nuevas (`RolAdministradorPropio` y `RolesAdministradorPropioAyuda` ya existen).
- **Tests**: unit de Application e integración (`Usuarios/*`).
- **Docs**: sin cambios previstos: `backend.md` ("Administración de usuarios y roles → Roles") ya recoge las reglas.

### Fuera de alcance

- Que un profesor dé o quite el perfil de administrador o gestione cuentas de administradores (E03).
- Avisar a la persona de que se le ha dado o quitado el perfil (historia: «Fuera de alcance»; R6).
- Distintos niveles de administrador (ADR-N-0015).

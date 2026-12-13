# Tasks

Historia: E01-HU02. Requiere haber aplicado antes `e01-hu01-iniciar-y-cerrar-sesion`. Reglas:
[backend.md](../../../docs/dev-standards/backend.md), [autenticacion.md](../../../docs/dev-standards/autenticacion.md),
[tests.md](../../../docs/dev-standards/tests.md).

## 1. Aplicación (backend.md → CQRS y autorización)

- [x] 1.1 Crear el ayudante que levanta el bloqueo (`SetLockoutEndDateAsync(null)` + `ResetAccessFailedCountAsync`) y usarlo en `DesbloquearUsuarioCommand`. Sin cambios de autorización. Verificación: unit test del ayudante y `DesbloquearUsuarioCommand` sigue en verde (CA5).
- [x] 1.2 `ResetPasswordCommand`: levantar el bloqueo tras fijar la contraseña correctamente. Mantiene su marca de autorización. Verificación: unit test y test de integración de CA7 (contraseña inválida no levanta el bloqueo).
- [x] 1.3 `RestablecerPasswordUsuarioCommand`: levantar el bloqueo tras restablecer o fijar la contraseña. Mantiene `[AuthorizeActions(Rol.Administrador)]`. Verificación: test de integración de CA8.

## 2. Tests (tests.md)

- [x] 2.1 Actualizar `Cuentas/BloqueoCuentaTests`: el intento que activa el bloqueo devuelve acceso no válido (CA1) y el siguiente con la contraseña correcta redirige a `/Account/Lockout`. Verificación: el test pasa con HU01 aplicado.
- [x] 2.2 Test de integración de CA2b (contraseña incorrecta durante el bloqueo: acceso no válido y sin prorrogar el bloqueo, RN4).
- [x] 2.3 Test de integración de CA3 (fin del bloqueo con `LockoutEnd` en el pasado) y de CA4 (recuento a cero; ya existe, se conserva).
- [x] 2.4 Test de integración de R2 con otro número de intentos y otra duración (`WithWebHostBuilder`, `Autenticacion:Bloqueo`).
- [x] 2.5 Test de integración de CA5 (el administrador desbloquea y la persona entra enseguida) si no existe ya en `Usuarios/`.
- [x] 2.6 Comprobar que `LockedOutMessage` existe en `Auth.resx` y `Auth.ca.resx` (sin claves nuevas). Verificación: `RecursoTextosTests` en verde.

## 3. Documentación

- [x] 3.1 Revisar `docs/dev-standards/autenticacion.md` ("Revocación de sesiones" y "Cuentas de usuario"): anotar que restablecer la contraseña levanta el bloqueo y el ayudante común, con confirmación del usuario. Verificación: revisión del diff.

## Workflow follow-up

- Aplicar tras `e01-hu01-iniciar-y-cerrar-sesion`; archivar ambos cambios al cerrar la unidad de trabajo, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

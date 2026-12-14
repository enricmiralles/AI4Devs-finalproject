# Proposal

> Historia de origen: [E01-HU13 — Desactivar, reactivar y desbloquear cuentas](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU13-desactivar-reactivar-y-desbloquear-cuentas.md)
> (RN5, CA12), con [E01-HU18](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU18-dar-y-quitar-perfil-de-administrador.md) RN7.
> Ambas se han vuelto a validar (2026-12-14).

## Why

La segunda revisión del PR #19 (N1) mostró que la regla «queda al menos un administrador activo» solo protegía una de las dos
formas de retirar a un administrador activo: quitarle el perfil. Desactivar su cuenta tiene el mismo efecto y no se comprobaba:
un administrador al que acaban de desactivar, con la sesión aún abierta, puede desactivar al otro y dejar la plataforma sin
ninguno. Además, las dos vías corrían en transacciones de distinto nivel, y PostgreSQL solo detecta los conflictos entre
transacciones serializables, así que una desactivación y una retirada del perfil simultáneas tampoco se frenaban entre sí.

## What Changes

- **Desactivar una cuenta administradora activa comprueba, con los datos de la BD, que queda otra cuenta administradora activa**
  (E01-HU13 RN5, CA12). Si no, se rechaza y la cuenta sigue activa. Desactivar una cuenta que no es administradora o que ya
  está inactiva no cambia nada y no se comprueba.
- **Una sola comprobación para las dos vías:** la de E01-HU18 RN7 (quitar el perfil) y la nueva comparten el código y los dos
  commands se ejecutan serializables, de modo que una desactivación y una retirada simultáneas no pueden dejar a la
  plataforma sin administrador.
- **El mensaje de error `SinAdministradorActivo` pasa a ser general** («no se puede hacer este cambio…»), porque ya no se
  refiere solo a quitar el perfil.

## Capabilities

### New Capabilities
- Ninguna.

### Modified Capabilities
- `estado-de-cuentas`: nuevo requisito: desactivar un administrador exige que quede otro activo. La regla equivalente de quitar
  el perfil ya está en `perfiles-de-cuenta`.

## Impact

- **Aplicación:** `CuentaAdministrada` (comprobación común), `DesactivarUsuarioCommand` (comprobación y aislamiento
  `Serializable`) y `ActualizarRolesUsuarioCommand` (usa la comprobación común).
- **Idioma:** el texto de `SinAdministradorActivo` (es, ca) deja de hablar solo de quitar el perfil.
- **API y cliente:** sin cambios de contrato (un código de error 400 más en `POST /api/usuarios/{id}/desactivacion`).
- **Tests:** unit de `DesactivarUsuarioCommand` e integración (`Usuarios/PerfilAdministradorApiTests`).

### Fuera de alcance

- Que un administrador desposeído con la sesión abierta pueda volver a darse el perfil (autorización con datos del momento).
- Contar como «activo» solo a quien puede entrar (sin bloqueo temporal ni correo pendiente): «activo» sigue siendo la situación
  `Activa` de la cuenta.

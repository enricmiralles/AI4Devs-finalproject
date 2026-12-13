# Proposal

> Historia de origen: [E01-HU05 — Mi cuenta: cambiar la contraseña](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU05-mi-cuenta.md).
> La historia está `Validada` (2026-12-13). Parte de la gestión de la cuenta que trae la base (páginas `Account/Manage/*`
> de Identity) y de lo implementado en E01-HU03 (marca de cambio obligatorio y cierre de las demás sesiones).

## Why

«Mi cuenta» ofrece hoy todo lo que trae la plantilla de Identity (perfil con teléfono, cambio de correo, verificación en dos
pasos, descarga y borrado de los datos y de la cuenta, logins externos), cuando la historia solo admite cambiar la propia
contraseña (R1, R5): las cuentas, y sus datos, las gestionan el administrador y el profesor. Además, cambiar la contraseña
desde «Mi cuenta» no quita la marca de cambio obligatorio (RN5) y la plataforma guarda el teléfono, que no debe guardar (R6).

## What Changes

- «Mi cuenta» pasa a ser solo la pantalla de cambio de contraseña: contraseña actual y la nueva escrita dos veces, con 6
  caracteres como mínimo y nada más (R1, R2, RN3, CA1, CA2, CA3).
- **BREAKING (funcional):** se retiran de «Mi cuenta» el perfil (teléfono), el cambio de correo, la verificación en dos pasos y
  la descarga y eliminación de los datos y de la cuenta (R5). Los logins externos se ocultan hasta E10-HU03.
- Cambiar la contraseña desde «Mi cuenta» quita la marca de cambio obligatorio, si la cuenta la tenía (RN5).
- Al cambiarla se cierran las demás sesiones de la cuenta y la actual sigue abierta (R8, CA11). Interpretación ya acordada en
  E01-HU03 y E01-HU04: «al momento» es como mucho la revalidación de 1 minuto de la sesión del otro dispositivo; las
  renovaciones de token caen al instante.
- La plataforma deja de guardar el teléfono (R6): sale de «Mi cuenta», del alta y de la edición de cuentas del administrador
  y del listado, y se borran los teléfonos ya guardados. Decisión del usuario: R6 se resuelve entero en esta historia (cubre
  también E01-HU14 R4/CA5, que solo lo comprobará).
- **BREAKING (API):** `Telefono` desaparece de los DTO de `/api/usuarios`: se sube la versión del cliente.
- Se fija con tests que el administrador cambia aquí su propia contraseña como cualquier otra persona (RN7).

## Capabilities

### New Capabilities
- `mi-cuenta`: qué puede hacer una persona con sesión sobre su propia cuenta (solo cambiar la contraseña), cómo la cambia y qué
  efectos tiene el cambio; y que la plataforma no guarda el teléfono.

### Modified Capabilities
<!-- Ninguna: cambio-obligatorio-de-contrasena trata el cambio al entrar con la marca; quitar la marca al cambiarla desde
     «Mi cuenta» (RN5) es un requisito de esta capacidad. -->

## Impact

- **Host** (`IrregularVerbsWeb/Components/Account`): `Manage/ChangePassword` pasa a ser «Mi cuenta» (`/Account/Manage`);
  se eliminan las páginas `Manage/Index`, `Email`, `TwoFactorAuthentication`, `EnableAuthenticator`, `ResetAuthenticator`,
  `GenerateRecoveryCodes`, `Disable2fa`, `PersonalData`, `DeletePersonalData` y el endpoint `DownloadPersonalData`;
  `ManageLayout`/`ManageNavMenu` sin menú de opciones; `DisponibilidadPaginasCuenta` (logins externos fuera hasta E10).
- **Aplicación**: `ChangePasswordCommand` (quita la marca); se eliminan los commands y queries que solo usaban las páginas
  retiradas (`ManageProfile`, `ManageEmail`, `ManageTwoFactor`, `ManagePersonalData`); `EditarUsuarioCommand` y
  `ListarUsuariosAdministracionQuery` sin teléfono.
- **Dominio**: `Usuario` sin el parámetro `telefono`.
- **DTO y cliente**: `EditarUsuarioRequest` y `UsuarioAdministracionDTO` sin `Telefono`; `ProfileInputModel` eliminado;
  `Usuarios.razor` sin el campo; `VersionCliente.Actual` y `Version`.
- **Persistencia**: migración de datos de `DbContext` que vacía el teléfono (y la verificación en dos pasos) de las cuentas.
- **Idioma**: textos que quedan sin uso y título de «Mi cuenta» (es, ca).
- **Tests**: unit de Application e integración (`UsuariosLocalesYRegistroTests`, `ProveedorCorreoTests`, `CookieApiTests`,
  `ResolucionIdiomaTests` usan páginas de `Account/Manage`).
- **Docs**: `docs/dev-standards/autenticacion.md` y `backend.md`, con confirmación del usuario.

### Fuera de alcance

Los de la historia: editar los propios datos, cambiar el correo, eliminar la propia cuenta y la verificación en dos pasos;
vincular la cuenta de Google (E10-HU03) y desvincularla. Además: el aviso para las cuentas de Google y el cambio con la marca
entrando con Google (E10-HU04, R7, CA8, CA9 movidos); la gestión de cuentas del administrador (E01-HU13, E01-HU14), de la que
aquí solo se quita el teléfono; la página `SetPassword` para cuentas sin contraseña (solo aparecen con proveedores
externos, E10); y «Mi cuenta» sin usuarios locales (`Autenticacion:LocalUsers = false`).

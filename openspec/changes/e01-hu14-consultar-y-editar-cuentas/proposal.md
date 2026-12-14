# Proposal

> Historia de origen: [E01-HU14 — Consultar y editar las cuentas](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU14-consultar-y-editar-cuentas.md).
> La historia está `Validada` (2026-12-14).

## Why

«Mi cuenta» ya no deja editar los datos (E01-HU05), así que el administrador es quien los corrige. Hoy solo puede cambiar el
nombre y unos apellidos opcionales (hasta 500 caracteres), no puede cambiar el correo ni reenviar la confirmación, la búsqueda
distingue los acentos y puede editar su propia cuenta, al contrario de lo que pide la historia.

## What Changes

- **Edición de los datos** (R3, CA4, CA16): nombre y apellidos obligatorios, de hasta 200 caracteres cada uno (hoy los
  apellidos son opcionales y admiten 500).
- **Cambio de correo** por el administrador (R5 a R7, R9 a R12; RN5): mismas reglas de formato y unicidad que el alta; si la
  instalación no exige confirmar el correo, se aplica enseguida; si lo exige, la cuenta queda pendiente de confirmar y recibe el
  correo de confirmación en la dirección nueva. El cambio es atómico con el envío, cierra las sesiones de la cuenta como mucho en
  el minuto siguiente e invalida los enlaces de confirmación y de recuperación enviados antes. Solo se trata como cambio si el
  correo cambia de verdad.
- **Reenvío del correo de confirmación** por el administrador a cualquier cuenta pendiente de confirmarlo (R8, R11, R12; CA10):
  el enlace anterior deja de valer y un fallo del envío se muestra como error.
- **Búsqueda por texto** en el correo, el nombre y los apellidos sin distinguir mayúsculas ni acentos (R2, RN3; CA2, CA17;
  ADR-N-0016).
- **Cuenta propia** (RN6, CA11): el administrador no puede editar sus datos, cambiar su correo ni reenviarse la confirmación.
- Ya cubierto y sin cambios: el listado con correo, nombre, apellidos, perfiles y situación, y los filtros por situación y por
  perfil (R1, R2; `estado-de-cuentas` y `perfiles-de-cuenta`); no se pide ni se muestra el teléfono (R4, RN2; CA5).

## Capabilities

### New Capabilities
- `datos-de-cuentas`: consulta del listado de cuentas por el administrador (contenido, búsqueda por texto y filtro por perfil),
  corrección del nombre y los apellidos, cambio del correo y reenvío del correo de confirmación, y qué de todo esto no puede
  hacer sobre su propia cuenta.

### Modified Capabilities
- Ninguna. La situación de la cuenta y su filtro siguen en `estado-de-cuentas`; la invalidación del enlace de recuperación al
  cambiar el correo ya la recoge `recuperacion-de-contrasena` («Validez del enlace»).

## Impact

- **Aplicación** (`AdministracionUsuarios`): `EditarUsuarioCommand` añade el correo, las reglas nuevas de nombre y apellidos, el
  rechazo de la cuenta propia y el cambio de correo con su confirmación; command nuevo para reenviar la confirmación.
- **Shared y DTO**: utilidad de búsqueda sin acentos en `IrregularVerbs.Shared`; `EditarUsuarioRequest` (correo; apellidos
  obligatorios de 200).
- **API**: `PUT /api/usuarios/{id}` cambia de contrato y hay un endpoint nuevo de reenvío. Exige subir `VersionCliente.Actual` y
  `Version`.
- **Cliente**: `Usuarios.razor` (modal de edición con el correo, sin «Editar» en la cuenta propia, botón de reenvío, búsqueda sin
  acentos) e `IUsuariosService`.
- **Idioma**: claves nuevas en `Textos` (es, ca).
- **Tests**: unit de Application e integración (`Usuarios/*`).
- **Docs**: `backend.md` ("Administración de usuarios y roles") y `autenticacion.md` ("Revocación de sesiones", "Recuperación de
  la contraseña olvidada"), con confirmación del usuario.

### Fuera de alcance

- Lo que el profesor consulta y corrige de sus alumnos (RN1: E03-HU04 y E03-HU06).
- Las cuentas con Google vinculado y su correo (R5, RN4, CA8: movidos a E10-HU04).
- Del resto de RN6, restablecer, fijar o exigir el cambio de la propia contraseña (E01-HU15), desactivarse (ya en
  `estado-de-cuentas`, E01-HU13) y quitarse perfiles (E01-HU09, E01-HU18).
- Que cada persona cambie su propio correo (E01-HU05) o se reenvíe la confirmación (E01-HU17).
- Avisar a la persona o a su correo anterior del cambio de correo: la duda sigue abierta en la historia, sin respuesta. Hueco
  funcional señalado; no se avisa mientras no se resuelva.

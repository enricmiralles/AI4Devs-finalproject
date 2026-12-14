# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Arquitectura del servidor",
"Administración de usuarios y roles"), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de
sesiones", "Recuperación de la contraseña olvidada", "Restricción del nombre de usuario"),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md) ("DTO compartidos y validación", "Versión del cliente"),
[frontend.md](../../../docs/dev-standards/frontend.md) ("Formularios en modal y pestañas"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md).
Motivación y alcance: `proposal.md`; requisitos: `specs/datos-de-cuentas`.

## Context

- **Edición actual.** `EditarUsuarioCommand` (`PUT /api/usuarios/{id}`, `EditarUsuarioRequest`) cambia el nombre (sin
  `Required`, 200) y los apellidos (opcionales, 500) con `Usuario.ActualizarDatos` y `UpdateAsync`. No rechaza la cuenta propia;
  `Usuarios.razor` muestra «Editar» en todas las filas. El modal de edición enseña el correo como texto, sin poder cambiarlo.
- **Alta.** `CrearUsuarioCommand` ya resuelve lo que necesita el cambio de correo: recorta y pasa a minúsculas, valida con
  `ValidadorEmail` y `NombreUsuario` (`UsuarioEmailInvalido`, `UsuarioEmailConAcentos`), comprueba la unicidad con
  `FindByEmailAsync`/`FindByNameAsync` (`UsuarioEmailEnUso`) y envía la confirmación con `EnlaceConfirmacionCorreo` dentro de la
  transacción, convirtiendo un fallo en `UsuarioCorreoNoEnviado` (método privado `EnviarAsync`).
- **Tokens y sello.** El enlace de confirmación usa el proveedor por defecto de Identity, que incluye el sello de seguridad; el
  de recuperación (`ProveedorTokenRecuperacionPassword`) deja de valer al cambiar el sello. `UserManager.SetEmailAsync` y
  `SetUserNameAsync` renuevan el sello y la revocación de sesiones de autenticacion.md hace el resto (refresh tokens al
  instante, cookie y circuito en ≤ 1 minuto).
- **Listado.** `ListarUsuariosAdministracionQuery` ya da correo, nombre, apellidos, perfiles, `Situacion` y `EmailConfirmado`;
  la búsqueda de `Usuarios.razor` se hace en el cliente con `Contains(..., OrdinalIgnoreCase)` sobre `Email` y
  `NombreCompleto`. El cliente WebAssembly carga todos los datos de globalización (`BlazorWebAssemblyLoadAllGlobalizationData`).
- **Versión del cliente.** `VersionCliente.Actual` y `Version` están en `20261213`.

## Goals / Non-Goals

**Goals:** cambio de correo atómico dentro de la edición; reenvío de la confirmación por el administrador; búsqueda sin acentos;
rechazo de la cuenta propia en estas acciones, en el servidor y en la pantalla.

**Non-Goals:** página o flujo nuevo para la persona (E01-HU17); aviso del cambio a la persona o al correo anterior (la historia
decide que no hay); usar el
flujo `ChangeEmail` de Identity (`ConfirmEmailChangeCommand`), que no se toca.

## Decisions

1. **El correo va en la misma edición.** `EditarUsuarioRequest` añade `Email` con los atributos de `CrearUsuarioRequest`
   (`Required`, `EmailAddress`, `RegularExpression(NombreUsuario.Patron)`, `MaxLength(200)`), y `Apellidos` pasa a `Required` +
   `MaxLength(200)`. Un solo `PUT` y un solo botón «Guardar», que es lo que describe R10 («guardar la cuenta con otro cambio»).
   - Alternativa descartada: un endpoint aparte para el correo — dos guardados para un mismo formulario y R10 perdería sentido.
2. **`EditarUsuarioCommand` en este orden**, todo dentro de la transacción de `TransactionPipeline`:
   1. Cuenta propia → `UsuarioNoPuedeGestionarSuCuenta` (RN6), antes de validar nada más.
   2. Nombre y apellidos recortados, obligatorios y ≤ 200 (`UsuarioDatosObligatorios`, `UsuarioDatosLongitud`).
   3. Correo normalizado (`Trim().ToLowerInvariant()`). Si es igual al actual, no se toca (R10). Si cambia: mismas reglas y
      claves que el alta y unicidad excluyendo la propia cuenta (RN5).
   4. `ActualizarDatos`; si cambia el correo, `SetEmailAsync` y `SetUserNameAsync` (el nombre de usuario es el correo), y
      `EmailConfirmed = !ExigeConfirmarEmail` (R6, R7); `UpdateAsync`.
   5. Si hay que confirmar, envío con `EnlaceConfirmacionCorreo`; un fallo lanza `UsuarioCorreoNoEnviado` y el rollback deja
      la cuenta como estaba (R11).
   - La validación, la unicidad y el envío se extraen de `CrearUsuarioCommand` a una utilidad interna de
     `AdministracionUsuarios` (`CorreoCuenta`: normalizar, validar, comprobar que está libre, enviar la confirmación) para que
     alta y edición no diverjan.
3. **Sesiones y enlaces por el sello.** El cambio de correo no hace nada específico para R9 y R12: el sello renovado por
   `SetEmailAsync`/`SetUserNameAsync` cierra las sesiones según "Revocación de sesiones" y deja sin valor los enlaces de
   confirmación y de recuperación emitidos antes. Los access tokens ya emitidos valen hasta caducar (ya documentado).
4. **Reenvío de la confirmación.** Command nuevo `ReenviarConfirmacionCorreoUsuarioCommand`
   (`[AuthorizeActions(Rol.Administrador)]`), `POST /api/usuarios/{id}/confirmacion-correo`, `RespuestaApi` sin datos:
   - Rechaza la cuenta propia (`UsuarioNoPuedeGestionarSuCuenta`) y una cuenta que no está pendiente
     (`UsuarioCorreoNoPendiente`: correo ya confirmado o instalación que no exige confirmarlo).
   - Renueva el sello (`UpdateSecurityStampAsync`) antes de generar el enlace, para que el anterior deje de valer (R12). Una
     cuenta pendiente no puede tener sesión ni enlace de recuperación (no se envía a cuentas pendientes), así que no tiene
     otros efectos.
   - Envía con `CorreoCuenta`; un fallo da `UsuarioCorreoNoEnviado` y el rollback deshace la renovación del sello.
   - «Pendiente» es `ExigeConfirmarEmail && !EmailConfirmed`, sea cual sea la situación que muestre el listado: una cuenta
     inactiva y sin confirmar también puede recibirlo (R8 dice «cualquier cuenta pendiente»).
   - Alternativa descartada: reutilizar `ReenviarConfirmacionCorreoCommand` de Identity — va por token de la página y no
     invalida el enlace anterior.
5. **Búsqueda sin acentos en el cliente.** Utilidad nueva `TextoBusqueda.Contiene(texto, buscado)` en `IrregularVerbs.Shared`
   (lógica pura, sin dependencias; el cliente la ve a través de `IrregularVerbs.DTO`), con
   `CultureInfo.InvariantCulture.CompareInfo.IndexOf(..., CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace)`. El filtro
   de `Usuarios.razor` la aplica a `Email`, `Nombre` y `Apellidos`. Sirve en prerender (servidor) y en WebAssembly (con los
   datos de globalización cargados), y la podrán reutilizar las demás búsquedas de la plataforma (ADR-N-0016). El listado ya llega entero al cliente, así que no hace falta tocar la consulta ni
   la BD (backend.md, "Collation y búsquedas por texto", se aplicaría si la búsqueda pasara al servidor).
6. **Pantalla.** En `Usuarios.razor`: sin «Editar» en la cuenta propia (CA11); el modal de edición añade el campo de correo y un
   aviso de que, si la instalación exige confirmarlo, la cuenta quedará pendiente (dato que la pantalla necesita:
   `AdministracionUsuariosDTO.ExigeConfirmarEmail`); botón «Reenviar confirmación» en las filas con `EmailConfirmado = false`
   cuando la instalación lo exige, salvo en la propia. Los errores se muestran en el modal o como mensaje de la página, como el
   resto de acciones.
7. **Versión del cliente.** Cambian el DTO y las rutas: `VersionCliente.Actual` y `Version` pasan a la fecha de implementación,
   retirando `20261213` (un cliente viejo enviaría la edición sin correo y fallaría la validación).

**Propuesta de ADR:** ninguna. El cambio directo del correo (frente al flujo `ChangeEmail` de Identity, que confirma antes de
cambiar) lo fija la propia historia (R6, R7).

## Risks / Trade-offs

- [Cuentas existentes sin apellidos (p. ej. la administradora del seed) no se podrán guardar sin rellenarlos] → es lo que pide
  R3; no se migra nada, se piden al editar.
- [Renovar el sello en el reenvío invalida un enlace de recuperación vigente] → una cuenta pendiente nunca lo recibe
  (recuperación no envía a cuentas pendientes).
- [Los access tokens ya emitidos siguen valiendo tras el cambio de correo] → comportamiento ya documentado; el cliente Blazor
  usa la cookie (≤ 1 minuto).
- [`IgnoreNonSpace` depende de ICU] → el servidor (Linux con ICU) y WebAssembly (globalización completa) la tienen; si algún
  despliegue activara `InvariantGlobalization`, la búsqueda volvería a distinguir acentos. Lo cubren unit tests de
  `TextoBusqueda` (en `Tests.IrregularVerbs.UnitTests.Application`, que ya ve `Shared` a través de `Domain`).

## Migration Plan

1. Desplegar con la nueva versión del cliente en `Version`; sin migraciones de BD.
2. Rollback: desplegar la versión anterior con su lista `Version`.

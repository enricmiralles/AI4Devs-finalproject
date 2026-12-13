# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) (CQRS, autorización, transacciones,
"Administración de usuarios y roles"), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Configuración de la
autenticación"), [api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO, validación y "Versión del cliente"),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md) y
[tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`; requisitos: `specs/alta-de-cuentas`.
Parte del diseño de `e01-hu06-crear-cuenta-por-invitacion` (forma de alta, datos, correo en minúsculas, enlace de
confirmación y error de envío), que se implementa antes.

## Context

- **Alta con contraseña escrita hoy.** Sin `EnviarCredencialesPorCorreo`, `CrearUsuarioCommand` exige `Password` (6-100
  caracteres, `UsuarioPasswordObligatoria`/`UsuarioPasswordLongitud`), y si `ExigirCambioPassword` marca la cuenta. La cuenta
  queda con `EmailConfirmed = false` y no se envía ningún correo. `ConfirmarPassword` (`[Compare]`, `[JsonIgnore]`) solo se
  valida en el cliente.
- Con `ExigeConfirmarEmail`, esa cuenta no puede entrar (E01-HU01) pero nadie le ha enviado la confirmación: hoy solo podría
  pedirla al entrar (E01-HU17).
- La disponibilidad no depende del correo: el modal pide la contraseña siempre que haya usuarios locales (RN5 ya se cumple).
- `ComprobarConfiguracionObligatoria` impide arrancar si se exige confirmar el correo sin proveedor real (RN5, segunda frase).
- `UsuariosApiTests` crea cuentas con `ExigirCambioPassword`.

## Goals / Non-Goals

**Goals:** cumplir los requisitos de `alta-de-cuentas` de E01-HU07 reutilizando lo que deja E01-HU06; una sola forma de alta
con contraseña, sin marca.

**Non-Goals:** cambiar la política de contraseñas (sigue en 6 caracteres como mínimo y 100 como máximo); comprobar la
coincidencia de las dos contraseñas en el servidor (la segunda no viaja, api-cliente.md); el perfil de profesor (E01-HU08).

## Decisions

1. **Sin «exigir el cambio» en el alta (decisión del usuario).** Se quita `ExigirCambioPassword` de `CrearUsuarioRequest`, del
   command y del modal. La cuenta con contraseña permanente nunca lleva la marca (R3). Exigir el cambio después sigue en el
   listado (`ExigirCambioPasswordCommand`, E01-HU15).
   - Alternativa descartada: conservar la casilla como tercera forma de alta — ninguna historia la recoge y contradice que la
     contraseña sea permanente.
   - Un cliente antiguo que envíe `exigirCambioPassword` verá que se ignora (System.Text.Json descarta la propiedad
     desconocida); la subida de versión le obliga a recargar.
2. **Confirmación del correo (R2, CA6).** Con `ExigeConfirmarEmail`, tras crear la cuenta el command envía el correo de
   confirmación con la misma utilidad que la invitación (`EnlaceConfirmacionCorreo`, E01-HU06 decisión 4) y el mismo tratamiento
   del error (`UsuarioCorreoNoEnviado` y rollback, E01-HU06 decisión 5). Sin `ExigeConfirmarEmail` no se envía nada y la cuenta
   queda sin confirmar, como hoy (el correo solo cuenta si se exige).
3. **Contraseña (RN2, CA3).** Se conservan las reglas actuales: `[StringLength(100, MinimumLength = 6)]` y `[Compare]` en el DTO,
   y en el servidor `UsuarioPasswordObligatoria`/`UsuarioPasswordLongitud` más la política de Identity (`RequiredLength = 6`, sin
   otros requisitos). El máximo de 100 ya existía; no lo prohíbe la historia («no se exige nada más» se refiere a la complejidad).
4. **Mensaje de éxito.** Con contraseña permanente se mantiene `UsuariosCreado` (sin correo); con invitación, `UsuariosCreadoYEnviado`.
5. **Versión del cliente.** Quitar `ExigirCambioPassword` cambia `CrearUsuarioRequest`: cubierto por la subida única de la rama
   (E01-HU05, tarea 3.4; E01-HU06, tarea 3.2).

## Risks / Trade-offs

- [El administrador ya no puede dar una contraseña inicial que la persona deba cambiar] → decisión del usuario; para eso está
  la invitación o exigir el cambio después desde el listado.
- [Las dos contraseñas solo se comparan en el cliente] → la API recibe una sola contraseña; quien llama a la API sin el
  cliente es responsable de ella. Es la regla general de api-cliente.md.
- [Este cambio depende de `e01-hu06-crear-cuenta-por-invitacion`] → se implementa y se archiva después de él.

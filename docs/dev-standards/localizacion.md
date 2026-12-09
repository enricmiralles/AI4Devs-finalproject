# Instrucciones de localización

Textos e idioma de la plataforma (español y catalán): recursos `.resx` de `IrregularVerbs.Idioma`, claves con `nameof`,
resolución de la cultura en el servidor y en WebAssembly, idioma de las respuestas de la API y traducción de los errores
de Identity. Las indicaciones generales están en [AGENTS.md](../../AGENTS.md); la comunicación entre el cliente y la API
(incluida la traducción de los errores en el cliente), en [api-cliente.md](api-cliente.md); el resto del servidor, en
[backend.md](backend.md); el resto del cliente, en [frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## Recursos y claves

**Localización.** `IrregularVerbs.Idioma` ofrece localizers fuertemente tipados basados en `.resx` (`Textos`, `Auth`, `Errores`),
registrados como singletons en `Program.cs` del host (los tres) y del cliente WebAssembly (`Textos` y `Errores`). Los ficheros de recursos tienen una variante por defecto
(`.resx`, español) y otra `.ca.resx` (catalán): al añadir una clave de recurso hay que añadirla en ambos.

Todos los textos nuevos de la plataforma (pantallas, mensajes y claves de error que devuelve la API) van en el recurso
`Textos` (`Recursos/Textos.resx` y `Textos.ca.resx`).
`Errores` solo se usa para los mensajes de error de los atributos de DataAnnotations de los DTO (ver "Formularios, DTO y validación" en [api-cliente.md](api-cliente.md)): una regla de validación nueva reutiliza una de sus claves o añade una nueva ahí (en `.resx`, `.ca.resx` y
`Errores.Designer.cs`).

Un test de `Tests.IrregularVerbs.UnitTests.Application` (`RecursoTextosTests`) comprueba que `Textos.resx` y `Textos.ca.resx`
tienen las mismas claves y ningún valor vacío. Fuera de `IrregularVerbs.Idioma` el recurso se referencia con el alias
`@using RecursosApp = IrregularVerbs.Idioma.Textos` (en C#: `using RecursosApp = ...;`) y se inyecta
`IStringLocalizer<RecursosApp>`; los `_Imports.razor` no importan el namespace `IrregularVerbs.Idioma` entero, sino sus tipos
con alias. (El recurso se llama `Textos` y no como el proyecto).

**Claves con `nameof`.** Desde Blazor (páginas, componentes, servicios del cliente) las claves de `IStringLocalizer` NO se
escriben como cadena: se usa `nameof(IrregularVerbs.Idioma.Recursos.Textos.<Clave>)` (o `...Recursos.Auth.<Clave>` en
los textos de Identity), para que una clave mal escrita o eliminada del recurso falle al compilar. Al añadir una clave
nueva hay que añadirla también a `Textos.Designer.cs` (se genera con Visual Studio; sin él, se edita a mano). Solo se admite la clave en
una variable cuando es dinámica por naturaleza (`codigoError` que devuelve la API en `ApiServiceBase`, o `Rol{nombre}`
en `TextosRol`); en ese caso los llamadores que la pasan usan `nameof` igualmente.

## Idioma de la plataforma

**Idioma de la plataforma.** La plataforma se ofrece en español (`es`, por defecto) y catalán (`ca`). Las culturas
soportadas están en un único sitio, `CulturasPlataforma` (`IrregularVerbs.Idioma`), y son culturas neutras: `ca-ES` cae en
`ca` por `FallBackToParentCultures`. El host las resuelve con `UseRequestLocalization` (justo después de
`UseHttpsRedirection`) y tres proveedores, en este orden: `CulturaApiRequestCultureProvider` (solo actúa en `/api`, con la
cabecera `X-Idioma`; ver "Idioma de la API"), cookie de cultura y `Accept-Language`; si ninguno encaja, `es`. No hay proveedor de query string. La cookie **solo** la escribe `GET /Culture/Set` (anónimo, a un año, con
redirección únicamente local): ningún otro código la crea, para que sin elección del usuario mande el navegador. La
cultura de WebAssembly no se guarda en otro almacén: `App.razor` declara `<html lang>` con la cultura de la petición y
`IrregularVerbsWeb.Client/Program.cs` la lee de ahí antes de `RunAsync`, de modo que el prerender y la parte interactiva
usan siempre la misma.

La API (`/api/*`) no usa la cookie ni `Accept-Language`: responde en el idioma de la cabecera `X-Idioma` y, sin ella, en
`es` (ver "Idioma de la API"). `IdiomaClienteHandler` la añade a cada llamada del
`"ApiClient"` con `CultureInfo.CurrentUICulture`, tanto en WebAssembly como en el host (prerender y circuito de
Server).

## Idioma de la API

**Idioma de la API.** Lo que el servidor genera en texto para una respuesta de `/api/*` (el `mensaje` de detalle, los
errores de Identity) sale en el idioma de la cabecera `X-Idioma` (`CulturasPlataforma.CabeceraIdioma`; `es`, `ca` o
una variante como `ca-ES`). Sin ella, o con un idioma no soportado, en español (`CulturasPlataforma.PorDefecto`): en la
API no se usan la cookie de cultura ni `Accept-Language` (`CulturaApiRequestCultureProvider`, el primer proveedor de
`UseRequestLocalization`). Los servicios del cliente la envían siempre con el idioma de la persona
(`IdiomaClienteHandler`, en el `"ApiClient"` de WebAssembly y del host); un cliente externo que quiera las respuestas
en catalán la añade.

**Errores de Identity traducidos.** `IdentityErrorDescriberTraducido` (`IrregularVerbsWeb/Infrastructure`, registrado con
`AddErrorDescriber`) da los mensajes de Identity en el idioma de la petición (claves `Identity<Método>` de `Textos`),
conservando el código de Identity (`DuplicateEmail`, `PasswordTooShort`...). Los textos de los commands de cuenta
también salen de `Textos` (p. ej. `RegistroNoDisponible`): ningún mensaje que vea la persona se escribe en inglés.

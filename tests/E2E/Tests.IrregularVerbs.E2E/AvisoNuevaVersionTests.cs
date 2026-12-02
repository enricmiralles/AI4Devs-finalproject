using System.Text.Json;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// specs/version-cliente: aviso de versión nueva. El aviso es un componente del layout que consulta <c>GET /api/version</c>
    /// después del primer render interactivo; el test intercepta esa llamada para simular que el despliegue ya es otro. Solo sale
    /// del navegador en WebAssembly (en Server la hace el servidor), así que antes se prepara WebAssembly
    /// (<see cref="E2ETestBase.PrepararWebAssemblyAsync"/>). Los selectores se apoyan en atributos <c>data-</c>, no en el texto
    /// de los recursos.
    /// </summary>
    public class AvisoNuevaVersionTests : E2ETestBase
    {
        private const string Aviso = "[data-aviso-nueva-version]";
        private const string BotonActualizar = "[data-aviso-nueva-version-actualizar]";

        // Descargar WebAssembly la primera vez puede tardar.
        private const float EsperaWebAssembly = 90_000;

        private static string RespuestaVersion(string versionActual, bool admitida) => JsonSerializer.Serialize(new
        {
            success = true,
            requestId = "e2e",
            error = (object?)null,
            data = new { versionActual, admitida },
        });

        [Fact]
        public async Task Si_el_despliegue_tiene_otra_version_aparece_el_aviso_y_el_boton_recarga_la_pagina()
        {
            await PrepararWebAssemblyAsync();

            // Versión que sirve el despliegue (la del cliente en marcha), antes de interceptar la consulta.
            var vigente = await Page.Context.APIRequest.GetAsync("/api/version");
            string versionServida = (await vigente.JsonAsync())!.Value.GetProperty("data").GetProperty("versionActual").GetString()!;
            string? versionEnviada = null;

            await Page.RouteAsync("**/api/version", async route =>
            {
                versionEnviada = route.Request.Headers.GetValueOrDefault("x-version-cliente");

                await route.FulfillAsync(new()
                {
                    Status = 200,
                    ContentType = "application/json",
                    Body = RespuestaVersion("29990101", admitida: true),
                });
            });

            await Page.GotoAsync("/");
            await Expect(Page.Locator(Aviso)).ToBeVisibleAsync(new() { Timeout = EsperaWebAssembly });

            // La llamada salió del navegador (WebAssembly) con la versión del cliente.
            Assert.Equal(versionServida, versionEnviada);

            // El aviso no recarga por su cuenta: la marca puesta en la página sigue ahí.
            await Page.EvaluateAsync("window.__marcaSinRecarga = true");
            await Page.WaitForTimeoutAsync(500);
            Assert.True(await Page.EvaluateAsync<bool>("window.__marcaSinRecarga === true"));

            await Page.Locator(BotonActualizar).ClickAsync();

            await Page.WaitForFunctionAsync("() => window.__marcaSinRecarga === undefined");
        }

        [Fact]
        public async Task Con_la_version_al_dia_no_se_muestra_ningun_aviso()
        {
            await PrepararWebAssemblyAsync();

            var respuesta = await Page.RunAndWaitForResponseAsync(
                () => Page.GotoAsync("/"),
                r => r.Url.Contains("/api/version"),
                new() { Timeout = EsperaWebAssembly });

            Assert.Equal(200, respuesta.Status);
            await Expect(Page.Locator(Aviso)).ToHaveCountAsync(0);
        }
    }
}

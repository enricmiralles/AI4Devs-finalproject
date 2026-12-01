using System.Security.Claims;
using IrregularVerbs.Application.Usuario.Auth.Login;
using IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins;
using IrregularVerbs.Application.Usuario.Auth.ManagePersonalData;
using IrregularVerbsWeb.Components.Account;
using IrregularVerbsWeb.Components.Account.Pages;
using IrregularVerbsWeb.Components.Account.Pages.Manage;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace Microsoft.AspNetCore.Routing;

// These endpoints are required by the Identity Razor components defined in the /Components/Account/Pages
// directory of this project. Every mutation goes through MediatR - none of these handlers touches
// UserManager/SignInManager/the DbContext directly.
internal static class IdentityComponentsEndpointRouteBuilderExtensions
{
    public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var accountGroup = endpoints.MapGroup("/Account");

        accountGroup.MapPost("/PerformExternalLogin", async (
            HttpContext context,
            [FromServices] IMediator mediator,
            [FromForm] string provider,
            [FromForm] string returnUrl) =>
        {
            IEnumerable<KeyValuePair<string, StringValues>> query = [
                new("ReturnUrl", returnUrl),
                new("Action", ExternalLogin.LoginCallbackAction)];

            var redirectUrl = UriHelper.BuildRelative(
                context.Request.PathBase,
                "/Account/ExternalLogin",
                QueryString.Create(query));

            var properties = await mediator.Send(new BuildExternalLoginChallengePropertiesQuery(provider, redirectUrl, null));
            return TypedResults.Challenge(properties, [provider]);
        });

        accountGroup.MapPost("/Logout", async (
            HttpContext context,
            [FromServices] IMediator mediator,
            [FromForm] string returnUrl) =>
        {
            await mediator.Send(new LogoutCommand());

            // returnUrl es relativa a la base (la página en la que estaba la persona). Una dirección de otro sitio lleva a la
            // página de inicio, sin error (DireccionLocal).
            string baseUri = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}/";
            return TypedResults.Redirect(DireccionLocal.Resolver(baseUri, returnUrl).AbsoluteUri);
        });

        var manageGroup = accountGroup.MapGroup("/Manage").RequireAuthorization();

        manageGroup.MapPost("/LinkExternalLogin", async (
            HttpContext context,
            [FromServices] IMediator mediator,
            [FromForm] string provider) =>
        {
            // Clear the existing external cookie to ensure a clean login process.
            await context.SignOutAsync(IdentityConstants.ExternalScheme);

            var redirectUrl = UriHelper.BuildRelative(
                context.Request.PathBase,
                "/Account/Manage/ExternalLogins",
                QueryString.Create("Action", ExternalLogins.LinkLoginCallbackAction));

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var properties = await mediator.Send(new BuildExternalLoginChallengePropertiesQuery(provider, redirectUrl, userId));
            return TypedResults.Challenge(properties, [provider]);
        });

        manageGroup.MapPost("/DownloadPersonalData", async (
            HttpContext context,
            [FromServices] IMediator mediator) =>
        {
            var fileBytes = await mediator.Send(new GetPersonalDataExportQuery(context.User));
            if (fileBytes is null)
            {
                return Results.NotFound();
            }

            context.Response.Headers.TryAdd("Content-Disposition", "attachment; filename=PersonalData.json");
            return TypedResults.File(fileBytes, contentType: "application/json", fileDownloadName: "PersonalData.json");
        });

        return accountGroup;
    }
}

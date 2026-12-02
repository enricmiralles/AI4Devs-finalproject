using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Mensajes de error de ASP.NET Core Identity en el idioma de la petición (recurso <c>Textos</c>, claves <c>Identity*</c>),
/// en lugar de los de Identity, que están en inglés. El código de cada error es el de Identity (el nombre del método), así
/// que se puede seguir comprobando igual (p. ej. <c>DuplicateEmail</c>). En las páginas de cuenta el idioma es el de la
/// persona; en la API, el de la cabecera <c>X-Idioma</c> (ver <see cref="CulturaApiRequestCultureProvider"/>).
/// </summary>
public sealed class IdentityErrorDescriberTraducido(IStringLocalizer<RecursosApp> localizer) : IdentityErrorDescriber
{
    private static IdentityError Error(string codigo, LocalizedString descripcion) => new() { Code = codigo, Description = descripcion.Value };

    public override IdentityError DefaultError() => Error(nameof(DefaultError), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityDefaultError)]);
    public override IdentityError ConcurrencyFailure() => Error(nameof(ConcurrencyFailure), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityConcurrencyFailure)]);
    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordMismatch)]);
    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityInvalidToken)]);
    public override IdentityError RecoveryCodeRedemptionFailed() => Error(nameof(RecoveryCodeRedemptionFailed), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityRecoveryCodeRedemptionFailed)]);
    public override IdentityError LoginAlreadyAssociated() => Error(nameof(LoginAlreadyAssociated), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityLoginAlreadyAssociated)]);
    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityInvalidUserName), userName ?? string.Empty]);
    public override IdentityError InvalidEmail(string? email) => Error(nameof(InvalidEmail), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityInvalidEmail), email ?? string.Empty]);
    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityDuplicateUserName), userName]);
    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityDuplicateEmail), email]);
    public override IdentityError InvalidRoleName(string? role) => Error(nameof(InvalidRoleName), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityInvalidRoleName), role ?? string.Empty]);
    public override IdentityError DuplicateRoleName(string role) => Error(nameof(DuplicateRoleName), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityDuplicateRoleName), role]);
    public override IdentityError UserAlreadyHasPassword() => Error(nameof(UserAlreadyHasPassword), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityUserAlreadyHasPassword)]);
    public override IdentityError UserLockoutNotEnabled() => Error(nameof(UserLockoutNotEnabled), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityUserLockoutNotEnabled)]);
    public override IdentityError UserAlreadyInRole(string role) => Error(nameof(UserAlreadyInRole), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityUserAlreadyInRole), role]);
    public override IdentityError UserNotInRole(string role) => Error(nameof(UserNotInRole), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityUserNotInRole), role]);
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordTooShort), length]);
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error(nameof(PasswordRequiresUniqueChars), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordRequiresUniqueChars), uniqueChars]);
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error(nameof(PasswordRequiresNonAlphanumeric), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordRequiresNonAlphanumeric)]);
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordRequiresDigit)]);
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordRequiresLower)]);
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.IdentityPasswordRequiresUpper)]);
}

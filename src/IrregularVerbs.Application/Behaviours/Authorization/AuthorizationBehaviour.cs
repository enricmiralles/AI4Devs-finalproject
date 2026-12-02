using IrregularVerbs.Application.Interfaces;
using MediatR;
using System.Reflection;

namespace IrregularVerbs.Application.Behaviours.Authorization
{
    /// <summary>
    /// Comprueba antes de ejecutar el request las reglas que declara: <see cref="SinReglasAccesoAttribute"/> continúa sin
    /// comprobar nada; <see cref="RequiereSesionAttribute"/>, <see cref="RequiereUsuarioAttribute"/> y
    /// <see cref="AuthorizeActionsAttribute"/> exigen una sesión (401); <see cref="RequiereUsuarioAttribute"/> exige además
    /// que sea de una persona y no de una aplicación (403), y cada política de <see cref="AuthorizeActionsAttribute"/> debe
    /// cumplirse (403, AND entre varias).
    /// </summary>
    public class AuthorizationBehaviour<TRequest, TResponse>(ICurrentUser actualUsuario)
       : IPipelineBehavior<TRequest, TResponse> where TRequest
           : IRequest<TResponse>
    {
        protected readonly ICurrentUser _actualUsuario = actualUsuario;

        public async Task<TResponse> Handle(TRequest request,
                                            RequestHandlerDelegate<TResponse> next,
                                            CancellationToken cancellationToken)
        {
            Type tipo = request.GetType();

            if (tipo.GetCustomAttribute<SinReglasAccesoAttribute>() == null)
            {
                List<AuthorizeActionsAttribute> politicas = tipo.GetCustomAttributes<AuthorizeActionsAttribute>().ToList();
                bool requiereUsuario = tipo.GetCustomAttribute<RequiereUsuarioAttribute>() != null;

                if (politicas.Count > 0 || requiereUsuario || tipo.GetCustomAttribute<RequiereSesionAttribute>() != null)
                {
                    if (!this._actualUsuario.EstaAutenticado)
                    {
                        throw new UnauthorizedAccessException();
                    }

                    if (requiereUsuario && !this._actualUsuario.EsUsuario)
                    {
                        throw new IrregularVerbs.Shared.Exceptions.ForbidenException();
                    }

                    foreach (AuthorizeActionsAttribute atributo in politicas)
                    {
                        if (!await this._actualUsuario.CumplePoliticaAsync(atributo.Politica))
                        {
                            throw new IrregularVerbs.Shared.Exceptions.ForbidenException();
                        }
                    }
                }
            }

            return await next();
        }
    }
}

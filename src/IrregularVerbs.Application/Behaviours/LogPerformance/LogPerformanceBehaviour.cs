using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.Extensions.Configuration;

using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

namespace IrregularVerbs.Application.Behaviours.LogPerformance
{
    [TransactionLevel(Level = TransactionLevel.None)]
    public class LogPerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest
            : IRequest<TResponse>
    {
        private readonly Stopwatch _sw = new();
        protected readonly IHttpRequestInfo _requestInfo;
        protected readonly IRepositoryLogAccionesEF _logAccionesRepository;
        protected readonly ILogPerformanceRequestIdentifier _requestID;
        private readonly IConfiguration _config;
        private readonly TimeProvider _timeProvider;


        private bool doLogSuccess = true;
        private bool logContentSuccess = false;
        private bool doLogErrors = true;
        private bool logContentErrors = false;

        public LogPerformanceBehaviour(IHttpRequestInfo requestInfo, IRepositoryLogAccionesEF logAccionesRepository,
                                           ILogPerformanceRequestIdentifier requestID, IConfiguration config,
                                           TimeProvider timeProvider)
        {
            this._requestInfo = requestInfo;
            this._logAccionesRepository = logAccionesRepository;
            this._requestID = requestID;
            this._config = config;
            this._timeProvider = timeProvider;

            try
            {
                doLogSuccess = config.GetValue<bool>("LogPerformance:Success:Enabled");
            }
            catch { doLogSuccess = true; }

            try
            {
                doLogErrors = config.GetValue<bool>("LogPerformance:Errors:Enabled");
            }
            catch { doLogErrors = true; }

            try
            {
                logContentSuccess = config.GetValue<bool>("LogPerformance:Success:SaveContent");
            }
            catch { logContentSuccess = false; }

            try
            {
                logContentErrors = config.GetValue<bool>("LogPerformance:Errors:SaveContent");
            }
            catch { logContentErrors = true; }
        }

        public async Task<TResponse> Handle(TRequest request,
                                            RequestHandlerDelegate<TResponse> next,
                                            CancellationToken cancellationToken)
        {
            var fecha = _timeProvider.GetLocalNow().DateTime;
            var user = _requestInfo.GetUserName();
            try
            {

                bool exclude = false;
                bool forceInclude = false;
                List<LogPerformanceExcludeAttribute> logExcludeAttributes = request.GetType().GetCustomAttributes<LogPerformanceExcludeAttribute>().ToList();


                List<LogPerformanceIncludeContent> logIncludeAttributes = request.GetType().GetCustomAttributes<LogPerformanceIncludeContent>().ToList();

                if ((logIncludeAttributes?.Count ?? 0) > 0)
                {
                    forceInclude = true;
                }

                if ((logExcludeAttributes?.Count ?? 0) > 0)
                {
                    exclude = true;
                }
                

                _sw.Start();
                var response = await next();
                _sw.Stop();

                if (forceInclude || (doLogSuccess && !exclude))
                {
                    try
                    {
                        var pathAndQuery = _requestInfo.GetUrl();
                        var bodyStr = "";

                        string jsonString = "";

                        if (logContentSuccess || forceInclude)
                        {
                            List<LogPerformanceExcludeContent> logExcludeContentAttributes = request.GetType().GetCustomAttributes<LogPerformanceExcludeContent>().ToList();

                            // Como en el log de errores: [LogPerformanceExcludeContent] deja el contenido fuera, no dentro.
                            if (forceInclude || ((logExcludeContentAttributes?.Count ?? 0) == 0))
                            {
                                bodyStr = await _requestInfo.GetBody();

                                JsonSerializerOptions option = new JsonSerializerOptions() { ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve };

                                jsonString = JsonSerializer.Serialize(request, option);
                            }
                        }

                        var logEntity = new LogPerformanceEntity(request.GetType().Name,
                                                                _requestID.GetRequestIdentifier(),

                                                                pathAndQuery ?? "",
                                                                bodyStr,
                                                                jsonString,
                                                                fecha,
                                                                _sw.ElapsedMilliseconds,
                                                                "",
                                                                user ?? "");
                        await _logAccionesRepository.LogAccionesAñadirAsync(logEntity, cancellationToken);
                    }
                    catch (Exception)
                    {
                    }
                }
                return response;

            }
            catch (Exception ex)
            {
                if (doLogErrors)
                {
                    //Variable para saber que tipo de exception de be lanzar en función de si se ha registrado el error o no.
                    bool registroErrorCorrecto = false;

                    try
                    {
                        var pathAndQuery = _requestInfo.GetUrl();

                        string jsonString = "";
                        string resultado = "Error";

                        if (ex is ValidationException)
                        {
                            resultado = "Warning";
                        }
                        var bodyStr = "";
                        if (logContentErrors)
                        {


                            List<LogPerformanceExcludeContent> logExcludeContentAttributes = request.GetType().GetCustomAttributes<LogPerformanceExcludeContent>().ToList();

                            if ((logExcludeContentAttributes?.Count ?? 0) == 0)
                            {

                                bodyStr = await _requestInfo.GetBody();

                                JsonSerializerOptions option = new JsonSerializerOptions() { ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve };
                                jsonString = JsonSerializer.Serialize(request, option);
                            }
                        }
                        var logEntity = new LogPerformanceEntity(request.GetType().Name,
                                                                 _requestID.GetRequestIdentifier(),

                                                                 pathAndQuery ?? "",
                                                                 bodyStr,
                                                                 jsonString,
                                                                 fecha,
                                                                 _sw.ElapsedMilliseconds,
                                                                 ex.ToString(),
                                                                 user ?? "");
                        await _logAccionesRepository.LogAccionesAñadirErrorAsync(logEntity, cancellationToken);

                        registroErrorCorrecto = true;
                    }
                    catch (Exception)
                    {

                    }

                    if (registroErrorCorrecto)
                    {
                        //No debe lanzar una exception normal. Lanza una excepcion indicando queel error ya se ha tratado y está registrado.
                        //De esta forma el usuario no obtiene información técnica, solo el código de error.

                        throw new RegisterdException(_requestID.GetRequestIdentifier(), ex);

                    }

                }
                throw;
            }
        }
    }
}

# Imagen de la aplicación (IrregularVerbsWeb). El contexto de build es la RAÍZ del repositorio:
#   docker build -f src/IrregularVerbsWeb/Dockerfile .
# La usan tanto docker-compose.yml (VS Code) como el perfil "Docker" de Visual Studio.
# Orden de las fases: base, estilos, build, publish, debug, final. Visual Studio usa 'base' (modo rápido) y la última ('final').

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# CSS de la aplicación con Tailwind CSS (necesita Node.js, que la imagen del SDK no trae): se genera aquí y se copia a la fase
# de compilación, que lo compila con CompilarCssTailwind=false (ver IrregularVerbsWeb.csproj). Tailwind busca las clases en
# los .razor/.cs del host y del cliente, así que necesita todo src/.
FROM node:22-bookworm-slim AS estilos
WORKDIR /src
COPY src/IrregularVerbsWeb/package.json src/IrregularVerbsWeb/package-lock.json IrregularVerbsWeb/
RUN cd IrregularVerbsWeb && npm ci --no-fund --no-audit
COPY src/ .
RUN cd IrregularVerbsWeb && npm run css

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# Debug por defecto: la configuración Release del proyecto no compila hoy (Program.cs referencia workers que solo
# existen bajo #if DEBUG). Cuando se arregle, cambiar el valor por defecto a Release.
ARG BUILD_CONFIGURATION=Debug
WORKDIR /src
COPY src/ .
COPY --from=estilos /src/IrregularVerbsWeb/wwwroot/app.css IrregularVerbsWeb/wwwroot/app.css
RUN dotnet restore "IrregularVerbsWeb/IrregularVerbsWeb.csproj"
RUN dotnet build "IrregularVerbsWeb/IrregularVerbsWeb.csproj" -c $BUILD_CONFIGURATION --no-restore -p:CompilarCssTailwind=false

FROM build AS publish
ARG BUILD_CONFIGURATION=Debug
RUN dotnet publish "IrregularVerbsWeb/IrregularVerbsWeb.csproj" -c $BUILD_CONFIGURATION --no-build -o /app/publish /p:UseAppHost=false -p:CompilarCssTailwind=false

# Fase de depuración para VS Code: añade vsdbg y curl (healthcheck). Las rutas del .pdb apuntan a /src.
FROM base AS debug
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl unzip \
    && rm -rf /var/lib/apt/lists/* \
    && curl -sSL https://aka.ms/getvsdbgsh | bash /dev/stdin -v latest -l /vsdbg
USER $APP_UID
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IrregularVerbsWeb.dll"]

# Fase de hot reload para VS Code (docker-compose.watch.yml): SDK + `dotnet watch`, sin copiar el código. El código se monta
# en /src (solo lectura) y la salida de compilación va a /artifacts (volumen), ver src/Directory.Build.props. Lleva vsdbg y
# procps para poder enganchar el depurador eligiendo el proceso.
# El servidor de recarga del navegador de dotnet watch solo escucha en loopback (localhost:5098, la dirección que anuncia al
# navegador): socat lo expone en 0.0.0.0:5099, que docker-compose.watch.yml publica como localhost:5098 del host.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS watch
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl unzip procps socat \
    && rm -rf /var/lib/apt/lists/* \
    && curl -sSL https://aka.ms/getvsdbgsh | bash /dev/stdin -v latest -l /vsdbg \
    && mkdir -p /artifacts \
    && chown $APP_UID /artifacts
ENV IRREGULARVERBS_WATCH=true \
    DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true \
    DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER=1 \
    DOTNET_WATCH_AUTO_RELOAD_WS_HOSTNAME=localhost \
    DOTNET_WATCH_AUTO_RELOAD_WS_PORT=5098 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1
USER $APP_UID
WORKDIR /src
EXPOSE 8080
EXPOSE 8081
EXPOSE 5099
ENTRYPOINT ["sh", "-c", "socat TCP-LISTEN:5099,fork,reuseaddr TCP:127.0.0.1:${DOTNET_WATCH_AUTO_RELOAD_WS_PORT} & exec dotnet watch run --project IrregularVerbsWeb/IrregularVerbsWeb.csproj --no-launch-profile --non-interactive"]

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IrregularVerbsWeb.dll"]

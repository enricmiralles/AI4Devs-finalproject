#!/usr/bin/env bash
# Ejecuta la web en local (SDK de .NET, sin contenedor) con `dotnet watch` contra el PostgreSQL del servicio 'db' de Docker.
# Lee el .env de la raíz (el mismo que usa Docker) sin interpretarlo como shell, porque sus valores llevan ';' y '!'.
# Las cadenas de conexión del .env apuntan al host 'db' (red de Docker): desde fuera del contenedor, la BD está en
# localhost:15432 (puerto publicado por docker-compose.yml).
set -euo pipefail
cd "$(dirname "$0")/.."

while IFS= read -r linea || [ -n "$linea" ]; do
  linea="${linea%$'\r'}"
  [[ -z "$linea" || "$linea" == \#* || "$linea" != *=* ]] && continue
  export "${linea%%=*}=${linea#*=}"
done < .env

for var in ConnectionStrings__DefaultConnection ConnectionStrings__LogConnection; do
  valor="${!var:-}"
  export "$var=${valor//Host=db;Port=5432/Host=localhost;Port=15432}"
done

export ASPNETCORE_ENVIRONMENT=Development
export DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true

cd src/IrregularVerbsWeb
exec dotnet watch run --launch-profile https

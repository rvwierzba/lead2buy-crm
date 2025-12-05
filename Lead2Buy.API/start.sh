#!/bin/bash
set -e

# Aguarda o Postgres ficar disponível
echo "Aguardando Postgres ficar pronto..."
until pg_isready -h db -U postgres; do
  sleep 2
done

# Força a senha do usuário postgres
echo "Forçando senha do Postgres..."
PGPASSWORD=$POSTGRES_PASSWORD psql -h db -U postgres -d $POSTGRES_DB -c "ALTER USER postgres WITH PASSWORD '$POSTGRES_PASSWORD';" || true

echo "Iniciando a API .NET..."
exec dotnet Lead2Buy.API.dll

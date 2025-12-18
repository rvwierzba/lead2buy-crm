#!/bin/bash
set -e

echo "Aguardando Postgres ficar pronto..."
until pg_isready -h lead2buy-db -p 5432 -U postgres; do
  sleep 2
done

# Força a senha do usuário postgres (opcional)
echo "Forçando senha do Postgres..."
PGPASSWORD=$POSTGRES_PASSWORD psql -h lead2buy-db -p 5432 -U postgres -d $POSTGRES_DB -c "ALTER USER postgres WITH PASSWORD '$POSTGRES_PASSWORD';" || true

echo "✅ Banco pronto. Iniciando API (migrations serão aplicadas pelo Program.cs)..."

exec dotnet Lead2Buy.API.dll --urls "http://0.0.0.0:8080"

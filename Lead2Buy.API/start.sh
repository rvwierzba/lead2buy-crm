#!/bin/bash
set -e

echo "Aguardando Postgres ficar pronto..."
until pg_isready -h lead2buy-db -p 5432 -U postgres; do
  sleep 2
done

# Força a senha do usuário postgres (opcional, mas deixei como estava)
echo "Forçando senha do Postgres..."
PGPASSWORD=$POSTGRES_PASSWORD psql -h lead2buy-db -p 5432 -U postgres -d $POSTGRES_DB -c "ALTER USER postgres WITH PASSWORD '$POSTGRES_PASSWORD';" || true

echo "Verificando se migrations já foram aplicadas..."

MIGRATION_TABLE_EXISTS=$(PGPASSWORD=$POSTGRES_PASSWORD psql -h lead2buy-db -U postgres -d $POSTGRES_DB -tAc \
"SELECT COUNT(*) FROM information_schema.tables WHERE table_name='__EFMigrationsHistory';")

if [ "$MIGRATION_TABLE_EXISTS" -eq "0" ]; then
    echo "Nenhuma migration encontrada. Aplicando migrations..."
    dotnet ef database update
else
    echo "Migrations já aplicadas. Pulando etapa."
fi

echo "Iniciando a API..."
exec dotnet Lead2Buy.API.dll --urls "http://0.0.0.0:8080"

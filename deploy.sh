#!/bin/bash
set -e  # se algum comando falhar, o script para

echo "🚀 Iniciando deploy do Lead2Buy CRM no VPS..."

cd ~/lead2buy-crm

# 1. Atualizar código do GitHub
echo "📥 Atualizando repositório..."
git pull origin main

# 2. Build do frontend com memória extra
echo "🛠️ Buildando frontend Vue..."
cd lead2buy-frontend

# Instalar dependências (com limite de memória aumentado)
NODE_OPTIONS="--max_old_space_size=4096" npm install

# Build do frontend (usa swap se necessário)
NODE_OPTIONS="--max_old_space_size=4096" npm run build

cd ..

# 3. Derrubar containers antigos
echo "🧹 Derrubando containers antigos..."
docker-compose down

# 3.1 Limpar Docker para evitar acúmulo de lixo e encher o disco
echo "🧽 Limpando Docker antes do deploy..."
docker system prune -a --volumes -f

# 4. Subir containers novos
echo "⬆️ Subindo containers..."
docker-compose up -d --build

# 5. Checagem rápida
echo "🔍 Containers ativos:"
docker ps

# 6. Aplicar migrations no banco
echo "📦 Aplicando migrations no banco..."
docker run --rm --network lead2buy-crm_lead2buy-net \
  -v "$(pwd)":/src \
  -w /src/Lead2Buy.API \
  -e DB_CONNECTION="Host=lead2buy-db;Port=5432;Database=lead2buy_db;Username=postgres;Password=@RVWSecretLeadsData" \
  mcr.microsoft.com/dotnet/sdk:10.0 \
  bash -c "dotnet tool install --global dotnet-ef && export PATH=\"\$PATH:/root/.dotnet/tools\" && dotnet ef database update"

# 7. Verificar se o frontend foi montado corretamente
echo "🖥️ Verificando frontend no Nginx..."
docker exec lead2buy-nginx ls -l /usr/share/nginx/html | grep index.html || {
  echo "❌ index.html não encontrado no container Nginx!"
  exit 1
}

# 8. Testar API health
echo "🌐 Testando API health endpoint..."
if curl -sk https://crm.rvwtech.com.br/api/health | grep -q "Healthy"; then
  echo "✅ API respondeu corretamente!"
else
  echo "❌ API não respondeu como esperado!"
  exit 1
fi

echo "🎉 Deploy concluído com sucesso!"

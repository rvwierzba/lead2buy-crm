#!/bin/bash
set -e  # se algum comando falhar, o script para

echo "🚀 Iniciando deploy do Lead2Buy CRM no VPS..."

cd ~/lead2buy-crm

# 1. Atualizar código do GitHub
echo "📥 Atualizando repositório..."
git pull origin main

# 2. Build do frontend com memória extra
echo "🛠️ Buildando frontend Vue com mais memória..."
cd lead2buy-frontend
NODE_OPTIONS="--max_old_space_size=4096" npm install
NODE_OPTIONS="--max_old_space_size=4096" npm run build
cd ..

# 3. Derrubar containers antigos
echo "🧹 Derrubando containers antigos..."
docker-compose down

# 4. Subir containers novos
echo "⬆️ Subindo containers..."
docker-compose up -d --build

# 5. Checagem rápida
echo "🔍 Containers ativos:"
docker ps

# 6. Verificar se o frontend foi montado corretamente
echo "🖥️ Verificando frontend no Nginx..."
docker exec lead2buy-nginx ls -l /usr/share/nginx/html | grep index.html || {
  echo "❌ index.html não encontrado no container Nginx!"
  exit 1
}

# 7. Testar API health
echo "🌐 Testando API health endpoint..."
if curl -sk https://crm.rvwtech.com.br/api/health | grep -q "Healthy"; then
  echo "✅ API respondeu corretamente!"
else
  echo "❌ API não respondeu como esperado!"
  exit 1
fi

echo "🎉 Deploy concluído com sucesso!"

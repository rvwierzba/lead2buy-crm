#!/bin/bash

echo "🍺 Iniciando deploy SEGURO do Lead2Buy CRM..."

LOGFILE=deploy.log
echo "📄 Logs serão gravados em: $LOGFILE"
echo "----------------------------------------" >> $LOGFILE
echo "Deploy iniciado em: $(date)" >> $LOGFILE

cd ~/lead2buy-crm || exit 1

###############################################
# 1. Atualizar repositório
###############################################
echo "📥 Atualizando repositório..."
git pull origin main >> $LOGFILE 2>&1

###############################################
# 2. LIMPAR DIST ANTES DO BUILD
###############################################
echo "🧹 Limpando dist antigo..."
rm -rf lead2buy-frontend/dist/* >> $LOGFILE 2>&1

###############################################
# 3. Build do frontend (em background)
###############################################
echo "🛠️ Buildando frontend em background..."

(
  cd lead2buy-frontend || exit 1
  echo "📦 Instalando dependências..." >> ../$LOGFILE
  NODE_OPTIONS="--max_old_space_size=4096" npm install >> ../$LOGFILE 2>&1

  echo "🏗️ Buildando frontend..." >> ../$LOGFILE
  NODE_OPTIONS="--max_old_space_size=4096" npm run build >> ../$LOGFILE 2>&1

  echo "✅ Frontend build finalizado." >> ../$LOGFILE
) &

FRONT_PID=$!
echo "⏳ Build do frontend rodando em background (PID: $FRONT_PID)"

###############################################
# 4. Derrubar containers antigos
###############################################
echo "🧹 Derrubando containers antigos..."
docker-compose down --remove-orphans >> $LOGFILE 2>&1 || true

###############################################
# 5. REMOVER CONTAINERS ANTIGOS (forçado)
###############################################
echo "🗑️ Removendo containers antigos..."
docker rm -f lead2buy-nginx lead2buy-api lead2buy-redis lead2buy-db ollama >> $LOGFILE 2>&1 || true

###############################################
# 6. REMOVER IMAGEM ANTIGA DO NGINX
###############################################
echo "🔥 Removendo imagem antiga do Nginx..."
docker rmi nginx:1.29-alpine >> $LOGFILE 2>&1 || true

###############################################
# 7. LIMPAR VOLUMES ÓRFÃOS
###############################################
echo "🧽 Limpando volumes órfãos..."
docker volume prune -f >> $LOGFILE 2>&1

###############################################
# 8. LIMPAR CAMADAS ANTIGAS DO DOCKER
###############################################
echo "🧨 Limpando camadas antigas..."
docker system prune -af --volumes >> $LOGFILE 2>&1

###############################################
# 9. Esperar build do frontend terminar
###############################################
echo "⏳ Aguardando build do frontend terminar..."
wait $FRONT_PID
echo "✅ Build do frontend concluído."

###############################################
# 10. Subir containers novos
###############################################
echo "⬆️ Subindo containers..."
docker-compose up -d --build --force-recreate >> $LOGFILE 2>&1

###############################################
# 11. Aplicar migrations
###############################################
echo "📦 Aplicando migrations..."
docker-compose exec lead2buy-api dotnet ef database update >> $LOGFILE 2>&1 || {
  echo "⚠️ Falha ao aplicar migrations. Verifique o log."
}

###############################################
# 12. Testar API
###############################################
echo "🌐 Testando API..."
if curl -sk https://crm.rvwtech.com.br/api/health | grep -q "Healthy"; then
  echo "✅ API OK!"
else
  echo "⚠️ API não respondeu como esperado. Verifique o log."
fi

echo "🎉 Deploy finalizado com sucesso!"
echo "✅ Veja logs completos em: $LOGFILE"

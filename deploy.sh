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
# 2. LIMPAR DIST ANTES DO BUILD (CORREÇÃO CRÍTICA)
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
docker-compose down >> $LOGFILE 2>&1 || true

###############################################
# 5. Limpeza leve do Docker
###############################################
echo "🧽 Limpando Docker (modo seguro)..."
docker system prune -f >> $LOGFILE 2>&1

###############################################
# 6. Esperar build do frontend terminar
###############################################
echo "⏳ Aguardando build do frontend terminar..."
wait $FRONT_PID
echo "✅ Build do frontend concluído."

###############################################
# 7. Subir containers novos
###############################################
echo "⬆️ Subindo containers..."
docker-compose up -d --build >> $LOGFILE 2>&1

###############################################
# 8. Aplicar migrations
###############################################
echo "📦 Aplicando migrations..."
docker-compose exec lead2buy-api dotnet ef database update >> $LOGFILE 2>&1 || {
  echo "⚠️ Falha ao aplicar migrations. Verifique o log."
}

###############################################
# 9. Testar API
###############################################
echo "🌐 Testando API..."
if curl -sk https://crm.rvwtech.com.br/api/health | grep -q "Healthy"; then
  echo "✅ API OK!"
else
  echo "⚠️ API não respondeu como esperado. Verifique o log."
fi

echo "🎉 Deploy finalizado com sucesso!"
echo "✅ Veja logs completos em: $LOGFILE"

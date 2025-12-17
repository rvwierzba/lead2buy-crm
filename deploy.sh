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
# 2. Limpar dist antigo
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
# 5. Limpeza de bin/obj e migrations
###############################################
echo "🧨 Limpando migrations antigas..."
rm -rf Lead2Buy.API/Migrations >> $LOGFILE 2>&1

echo "🧨 Limpando bin/obj..."
find . -type d -name "bin" -exec rm -rf {} + >> $LOGFILE 2>&1
find . -type d -name "obj" -exec rm -rf {} + >> $LOGFILE 2>&1

###############################################
# 6. Recriar migrations
###############################################
echo "🛠️ Gerando migration inicial..."
cd Lead2Buy.API || exit 1
dotnet ef migrations add Initial >> ../$LOGFILE 2>&1

###############################################
# 7. NÃO aplicar migrations aqui
#    O start.sh inteligente fará isso
###############################################
cd ..

###############################################
# 8. Esperar build do frontend terminar
###############################################
echo "⏳ Aguardando build do frontend terminar..."
wait $FRONT_PID
echo "✅ Build do frontend concluído."

###############################################
# 9. Subir containers novos
###############################################
echo "⬆️ Subindo containers..."
docker-compose up -d --build --force-recreate >> $LOGFILE 2>&1

###############################################
# 10. Testar API
###############################################
echo "🌐 Testando API..."
sleep 5

if curl -s https://crm.rvwtech.com.br/api/health | grep -q "Healthy"; then
  echo "✅ API OK!"
else
  echo "⚠️ API não respondeu como esperado. Verifique o log."
fi

echo "🎉 Deploy finalizado com sucesso!"
echo "✅ Veja logs completos em: $LOGFILE"

# 📘 CRM com Vue.js + ASP.NET Core

## 🚀 Visão Geral
Este projeto é um **CRM moderno** que integra:
- **Back‑end:** ASP.NET Core 10, Entity Framework Core 9, SignalR, JWT para autenticação, OCR para leitura de PDFs.
- **Front‑end:** Vue.js (JavaScript), Pinia para gerenciamento de estado, Axios para chamadas à API, Vue Router para navegação.
- **Infraestrutura:** GitHub Actions para CI/CD, deploy em VPS com Nginx e certificado SSL.

---

## 🖥️ Front‑end (Vue.js)

### Estrutura
src/ components/ # Componentes reutilizáveis views/ # Páginas principais (Dashboard, Contacts, Admin, etc.) services/ # apiService.js, signalRService.js stores/ # Pinia stores (authStore, etc.) router/ # index.js com rotas e guards App.vue main.js

Código

### Principais funcionalidades
- **Autenticação:** login e registro via JWT, guard de rotas com `requiresAuth` e `requiresAdmin`.
- **Dashboard:** métricas, gráficos (LineChart, PieChart), insights automáticos, contatos recentes e tarefas.
- **Contatos:** CRUD completo, importação/exportação via CSV, template de importação.
- **Tarefas:** criação, atualização, exclusão e listagem por contato.
- **Chatbot:** interação com IA, suporte a upload de arquivos (OCR + análise).
- **Network:** gerenciamento de contatos de rede.
- **Admin:** gerenciamento de usuários e relatórios globais.
- **SignalR:** notificações em tempo real (ex.: respostas do chatbot).

### Serviços
- **`apiService.js`:** centraliza chamadas à API (`/api/auth`, `/api/contacts`, `/api/tasks`, `/api/chatbot`, etc.).
- **`signalRService.js`:** gerencia múltiplas conexões com hubs SignalR, reconexão automática, listeners e invocações.

### Rotas
- Protegidas com `meta.requiresAuth`.
- Rotas admin com `meta.requiresAdmin`.
- `router/index.js` possui guard assíncrono que verifica autenticação e permissões antes de cada navegação.

---

## ⚙️ Back‑end (ASP.NET Core)

### Estrutura
- **Autenticação:** JWT com refresh tokens.
- **Banco:** EF Core 9, migrations automáticas.
- **OCR:** upload de PDFs, processamento assíncrono, resposta via SignalR.
- **SignalR:** hub `/notificationHub` para notificações em tempo real.
- **Controllers:** `AuthController`, `ContactsController`, `TasksController`, `ChatbotController`, `AdminController`.

### Principais endpoints
- `/api/auth/register`, `/api/auth/login`
- `/api/contacts` (CRUD, import/export)
- `/api/tasks` (CRUD, por contato)
- `/api/chatbot/converse`, `/api/chatbot/converse-with-attachment`
- `/api/ocr/jobs` (enqueue OCR job)
- `/api/dashboard/*` (estatísticas)
- `/api/admin/*` (usuários, relatórios)

---

## 🔄 Pipeline de Testes (GitHub Actions)

Arquivo `.github/workflows/ci.yml`:

```yaml
name: CI

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  backend:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - run: dotnet restore
      - run: dotnet build --configuration Release --no-restore
      - run: dotnet test --configuration Release --no-build

  frontend:
    runs-on: ubuntu-latest
    defaults:
      run:
        working-directory: ./frontend
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-node@v4
        with:
          node-version: '20'
          cache: 'npm'
          cache-dependency-path: ./frontend/package-lock.json
      - run: npm ci
      - run: npm run lint --if-present
      - run: npm run test --if-present
      - run: npm run build
🌐 Deploy na VPS com SSL
Back‑end
Publicar:

bash
dotnet publish -c Release -o /var/www/api
Criar serviço systemd (/etc/systemd/system/crm-api.service):

ini
[Unit]
Description=CRM API
After=network.target

[Service]
WorkingDirectory=/var/www/api
ExecStart=/usr/bin/dotnet /var/www/api/CrmApi.dll
Restart=always
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
Ativar:

bash
systemctl enable crm-api
systemctl start crm-api
Front‑end
Build:

bash
npm run build
Copiar dist/ para /var/www/html.

Nginx com SSL
Exemplo de configuração (/etc/nginx/sites-available/crm):

nginx
server {
    listen 80;
    server_name seudominio.com;
    return 301 https://$host$request_uri;
}

server {
    listen 443 ssl http2;
    server_name seudominio.com;

    ssl_certificate /etc/letsencrypt/live/seudominio.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/seudominio.com/privkey.pem;

    # Front-end
    root /var/www/html;
    index index.html;
    location / {
        try_files $uri /index.html;
    }

    # API
    location /api {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }

    # SignalR Hub
    location /notificationHub {
        proxy_pass http://localhost:5000/notificationHub;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "Upgrade";
        proxy_set_header Host $host;
    }
}
📊 Organização do Sistema
Front: Vue.js com Pinia, Axios, Router, componentes modulares.

Back: ASP.NET Core com EF Core, JWT, SignalR, OCR.

CI/CD: GitHub Actions para testes automáticos.

Infra: VPS com Nginx, SSL via Let’s Encrypt, systemd para API.

👨‍💻 Instruções para Desenvolvedores
Rodar localmente
Back‑end

bash
dotnet restore
dotnet run
API disponível em http://localhost:5000.

Front‑end

bash
npm install
npm run dev
Front disponível em http://localhost:5173.

Testes
Back‑end: dotnet test

Front‑end: npm run test

✅ Conclusão
Este README cobre:

Estrutura e funcionalidades do front e back.

Pipeline de testes no GitHub.

Deploy na VPS com SSL.

Organização geral do sistema.

Instruções para rodar localmente e testar.
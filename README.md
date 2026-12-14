# Lead2Buy CRM

Plataforma completa de gestão comercial (CRM) para acompanhamento de **Leads**, **Oportunidades**, **Clientes Convertidos**, **Propostas**, **Agenda de Ações**, **Metas** e **Insights com IA**.

Construída com **ASP.NET Core 10** (back-end) e **Vue.js 3 + Pinia** (front-end), pronta para rodar tanto em **modo Demonstração Técnica** (SQLite zero-configuração com seed automático) quanto em **Produção** (Docker + PostgreSQL + Redis + Ollama + Nginx).

---

## Documentação Adicional

- **[AGENTS.md](AGENTS.md)** — Guia técnico para agentes de IA e desenvolvedores (convenções, comandos, arquitetura e armadilhas evitadas).
- **[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)** — Visão arquitetural detalhada (Back-end, Front-end, SignalR, Fluxo de Dados).
- **[docs/API.md](docs/API.md)** — Referência completa dos endpoints REST da API.

---

## Estrutura do Projeto

```text
lead2buy-crm/
├── Lead2Buy.sln               # Solução .NET (API + Tests)
├── Lead2Buy.API/              # API ASP.NET Core 10 + EF Core 9 + SignalR
│   ├── Controllers/           # Endpoints REST (/api/*)
│   ├── Data/                  # AppDbContext + DbSeeder (seed automático)
│   ├── Domain/                # Entidades de domínio
│   ├── DTOs/                  # Contratos de entrada e saída
│   ├── Enums/                 # Status, Temperaturas, Perfis, Tipos
│   ├── Hubs/                  # NotificationsHub (SignalR)
│   └── Services/              # Regras de negócio
├── Lead2Buy.Tests/            # Testes Unitários (EF InMemory) e Integração (WebApplicationFactory)
├── lead2buy-frontend/         # SPA Vue 3 + Vite + Pinia + Vue Router + ApexCharts
│   └── src/
│       ├── api/               # Módulos de chamadas HTTP
│       ├── components/        # Componentes reutilizáveis e gráficos
│       ├── layouts/           # DefaultLayout, AuthLayout, AdminLayout
│       ├── router/            # Rotas públicas, privadas e admin + guards
│       ├── services/          # apiService e signalRService
│       ├── stores/            # Stores Pinia por domínio
│       └── views/             # Telas do CRM
├── ollama/                    # Container opcional para IA local (Ollama)
├── docs/                      # Documentação técnica e referência da API
├── docker-compose.yml         # Orquestração completa (Postgres, Redis, API, Ollama, Nginx)
└── AGENTS.md                  # Documentação para agentes de código
```

---

## Funcionalidades Principais

- **Autenticação & Multi-Empresa**: Registro, Login JWT, `/auth/me`, recuperação/redefinição de senha, perfis `Admin` e `User`.
- **Gestão de Leads**: Listagem com busca e filtro por status, criação em etapas, edição em modal, página de detalhes completa, importação/exportação CSV.
- **Funil & Pipeline Kanban**: Quadros visuais com drag-and-drop (`Novo`, `Contato`, `Oportunidade`, `Follow-Up`, `Venda`, `Perdido`) e conversão automática para cliente.
- **Ações, Interações & Agenda**: Tarefas por lead, conclusão em 3 etapas, registro de ligações/WhatsApp/e-mails, calendário mensal e controle de atrasados.
- **Propostas & Arquivos**: Criação/edição de propostas comerciais por lead, alteração de status, download de resumo e upload/download de anexos.
- **Dashboard & Relatórios**: Visão executiva e detalhada, funil comparativo, vendas por cidade, desempenho por origem e por vendedor.
- **Metas & Auditoria**: Metas individuais e de equipe por período (`yyyy-MM`), ranking de vendedores, trilha de auditoria e insights.
- **Assistente IA & Network**: Chatbot contextualizado com dados do funil (Ollama + fallback inteligente) e gestão de contatos de networking.
- **Notificações em Tempo Real**: Hub SignalR (`/hubs/notifications`) com reconexão automática.

---

## Como Rodar Localmente (Modo Demonstração Técnica)

Em ambiente `Development`, a API utiliza **SQLite (`lead2buy_demo.db`)** automaticamente e popula dados iniciais via `DbSeeder`, sem necessidade de instalar PostgreSQL ou Redis.

### 1. Back-end (API)
```bash
dotnet restore Lead2Buy.sln
dotnet run --project Lead2Buy.API/Lead2Buy.API.csproj
```
- API disponível em: `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`
- Health check: `http://localhost:8080/api/health`

### 2. Front-end (Vue 3)
```bash
cd lead2buy-frontend
npm ci
npm run dev
```
- Front-end disponível em: `http://localhost:5173` (proxy automático de `/api` e `/hubs` para `:8080`).

### Credenciais de Demonstração (Seed Automático)
- **Administrador**: `admin@lead2buy.com` / `Admin@123`
- **Vendedor 1**: `carlos@lead2buy.com` / `User@123`
- **Vendedor 2**: `mariana@lead2buy.com` / `User@123`

*(A tela de login também oferece botões de preenchimento rápido para demonstração.)*

---

## Como Rodar com Docker (Produção / Stack Completa)

Configure o arquivo `.env` na raiz (com `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`, `DB_CONNECTION`, `JWT_KEY`, `JWT_ISSUER`, `JWT_AUDIENCE`) e execute:

```bash
cd lead2buy-frontend && npm ci && npm run build && cd ..
docker compose up -d --build
```

---

## Testes e Qualidade

### Back-end (Unitários + Integração API)
```bash
dotnet test Lead2Buy.Tests/Lead2Buy.Tests.csproj --no-restore --filter "FullyQualifiedName~Unit|FullyQualifiedName~ApiEndpointsTests"
```

### Front-end (Lint & Build)
```bash
cd lead2buy-frontend
npx eslint .
npm run build
```

---

## CI/CD

O workflow em `.github/workflows/ci.yml` executa automaticamente a cada push/PR na branch `main`:
1. Restore, build e testes do back-end (.NET 10).
2. Instalação, lint e build de produção do front-end (Node 20).

# Arquitetura — Lead2Buy CRM

## Visão Geral

O **Lead2Buy CRM** é uma aplicação full-stack dividida em dois serviços principais, com suporte opcional a IA local (Ollama) e tempo real (SignalR):

```text
[ Navegador (Vue 3 SPA) ]
        │
        ├── HTTP (/api/*) ──► [ Vite Proxy (:5173) / Nginx (:80) ] ──► [ Lead2Buy.API (.NET 10 :8080) ]
        └── WebSocket (/hubs/notifications) ──────────────────────────► [ SignalR NotificationsHub ]
                                                                                │
                                                       ┌────────────────────────┼────────────────────────┐
                                                       ▼                        ▼                        ▼
                                          [ PostgreSQL / SQLite ]          [ Redis ]               [ Ollama LLM ]
                                            (Dados principais)        (Opcional/Resiliente)     (Fallback inteligente)
```

## Back-end (`Lead2Buy.API`)

- **Camada de Apresentação (`Controllers/`)**: Controladores REST protegidos por JWT Bearer (`UserOrAdmin` e `AdminOnly`).
- **Middleware Global de Erros (`Program.cs`)**: Converte exceções de domínio (`UnauthorizedAccessException` -> 401, `KeyNotFoundException` -> 404, `ArgumentException`/`InvalidOperationException` -> 400) em respostas JSON padronizadas `{ message }`.
- **Camada de Negócio (`Services/`)**: Lógica de leads, funil, ações em 3 etapas, metas, auditoria, relatórios, autenticação e empresa.
- **Persistência (`Data/AppDbContext.cs`)**:
  - **Produção / Docker**: PostgreSQL 17 com Migrations automáticas (`db.Database.Migrate()`).
  - **Desenvolvimento / Demonstração**: SQLite (`lead2buy_demo.db`) com `EnsureCreated()` e `DbSeeder.SeedAsync()` populando empresa, usuários, origens, leads, oportunidades, clientes convertidos, propostas, tarefas, interações, metas e notificações.
- **Tempo Real (`Hubs/NotificationsHub.cs`)**: Agrupamento por `company:{companyId}` autenticado via JWT (`?access_token=...`).

## Front-end (`lead2buy-frontend`)

- **Vue 3 + Composition API + Pinia**: Gerenciamento de estado modular por domínio (`authStore`, `leadStore`, `dashboardStore`, `calendarStore`, `taskStore`, `proposalStore`, `fileStore`, `networkStore`, `chatStore`, `notificationStore`, `goals*Store`, `reportStore`).
- **Roteamento (`src/router/`)**:
  - `public.js`: `/login`, `/register`, `/forgot-password`, `/reset-password`.
  - `private.js`: `/` (Dashboard), `/leads`, `/leads/novo`, `/leads/:id`, `/funil`, `/pipeline`, `/agenda`, `/network`, `/relatorios`, `/profile`, `/configuracoes-empresa`.
  - `admin.js`: `/admin`, `/admin/users`, `/admin/create-admin`, `/admin/goals*`, `/admin/insights/ia`, `/admin/reports`.
- **Tema e Design System**: Variáveis CSS em `src/assets/css/main.css` com suporte a tema Claro/Escuro via `themeStore`.

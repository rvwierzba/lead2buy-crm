# AGENTS.md — Lead2Buy CRM

Guia de referência para agentes de IA e desenvolvedores que trabalham no repositório **Lead2Buy CRM**.

## 1. Estrutura do Repositório

- `Lead2Buy.sln`: Solução .NET contendo `Lead2Buy.API` e `Lead2Buy.Tests`.
- `Lead2Buy.API/`: Back-end em ASP.NET Core 10 (`.NET 10`, EF Core `9.0`, PostgreSQL + SQLite demo, Redis resiliente, SignalR, JWT, Swagger).
  - `Controllers/`: Endpoints REST (`/api/*`).
  - `Services/Interfaces/` & `Services/Implementations/`: Regras de negócio.
  - `Domain/`: Entidades EF Core.
  - `DTOs/`: Contratos de entrada/saída.
  - `Enums/`: `LeadStatus`, `LeadTemperature`, `UserRole`, `ActionType`, `ActionStatus`, `InteractionType`, `GoalType`.
  - `Data/AppDbContext.cs` & `Data/DbSeeder.cs`: Contexto EF Core e seed automático de demonstração.
  - `Hubs/NotificationsHub.cs`: Hub SignalR em `/hubs/notifications`.
- `Lead2Buy.Tests/`: Projeto xUnit (`Unit/` com EF InMemory e `Integration/` com `WebApplicationFactory<Program>` + SQLite ou Testcontainers Postgres).
- `lead2buy-frontend/`: Front-end em Vue 3 + Vite + Pinia + Vue Router + Axios + SignalR.
  - `src/api/`: Clientes HTTP modulares (`http.js` e `services/apiService.js` usando `baseURL: '/api'`).
  - `src/stores/`: Stores Pinia (`authStore`, `leadStore`, `dashboardStore`, `goals*Store`, `reportStore`, etc.).
  - `src/views/`: Telas organizadas por módulo (`Auth`, `Dashboard`, `Leads`, `Goals`, `Insights`, `Network`, `Users`, `Admin`, `CalendarView`).
  - `vite.config.js`: Proxy de `/api` e `/hubs` para `http://localhost:8080`.
- `ollama/`: Dockerfile e entrypoint para LLM local opcional.
- `.github/workflows/ci.yml`: Pipeline CI (build/testes .NET e lint/build Node).

## 2. Comandos Essenciais

### Back-end (.NET 10)
```bash
dotnet restore Lead2Buy.sln
dotnet build Lead2Buy.sln --no-restore
dotnet test Lead2Buy.Tests/Lead2Buy.Tests.csproj --no-restore --filter "FullyQualifiedName~Unit|FullyQualifiedName~ApiEndpointsTests"
```
Para rodar a API localmente em modo Demo (SQLite automático em `Development`, sem precisar de Postgres/Redis):
```bash
dotnet run --project Lead2Buy.API/Lead2Buy.API.csproj
# Disponível em http://localhost:8080 (Swagger em /swagger)
```

### Front-end (Vue 3 / Vite)
```bash
cd lead2buy-frontend
npm ci
npm run dev      # http://localhost:5173 (com proxy para API em :8080)
npm run build
npx eslint .
```

## 3. Convenções & Regras Críticas

1. **Enums serializados como inteiros** (`System.Text.Json` padrão):
   - `LeadStatus`: `0 = Novo`, `1 = Contato`, `2 = Oportunidade`, `3 = FollowUp`, `4 = Venda`, `5 = Perdido`.
   - `LeadTemperature`: `0 = Cold`, `1 = Warm`, `2 = Hot`.
   - `UserRole`: `0 = User`, `1 = Admin`.
2. **Permissões no Front-end (`authStore.can` e `v-can`)**:
   - `authStore.can()` normaliza `'vendedor'`/`'user'` para `'User'` e `'gestor'`/`'admin'` para `'Admin'`.
   - O `AuthResponseDto` retorna campos planos (`token`, `userId`, `companyId`, `fullName`, `companyName`, `email`, `role`). Sempre use `authStore.normalizeUser` ao manipular respostas de auth.
3. **Atualização de status no Kanban**:
   - Use `PATCH /api/leads/{id}/status` (`leadStore.updateLeadStatus`) em vez de `PUT /api/leads/{id}` parcial, para não sobrescrever campos obrigatórios do lead.
4. **Modo Demo vs Produção**:
   - Em `Development` (sem `DB_CONNECTION` e sem `DB_PROVIDER=postgres`), `Program.cs` usa SQLite (`lead2buy_demo.db`) com `EnsureCreated()` e `DbSeeder.SeedAsync(db)`.
   - Em `Production` (Docker), usa PostgreSQL (`UseNpgsql`) com `Migrate()`.
   - Redis usa `AbortOnConnectFail = false` para não derrubar a API se estiver indisponível localmente.
5. **Credenciais Demo (Seeded)**:
   - Admin: `admin@lead2buy.com` / `Admin@123`
   - Vendedor: `carlos@lead2buy.com` / `User@123` e `mariana@lead2buy.com` / `User@123`

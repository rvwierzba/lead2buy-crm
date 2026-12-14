# Referência da API — Lead2Buy CRM

Base URL local: `http://localhost:8080/api` (ou `/api` via proxy do Vite/Nginx).  
Swagger UI: `http://localhost:8080/swagger`  
Health Check: `GET /api/health`

## Autenticação (`/api/auth`)
- `POST /api/auth/register` — Cadastro público de usuário/empresa.
- `POST /api/auth/register-admin` *(AdminOnly)* — Cria novo administrador na empresa.
- `POST /api/auth/login` — Autentica e retorna `{ token, userId, companyId, fullName, companyName, email, role }`.
- `GET /api/auth/me` *(Auth)* — Retorna os dados do usuário autenticado.
- `POST /api/auth/forgot-password` — Gera token de redefinição de senha.
- `POST /api/auth/reset-password` — Redefine senha com token válido.

## Leads (`/api/leads`)
- `GET /api/leads?search=&status=&responsibleId=&sourceId=` — Lista leads com filtros.
- `GET /api/leads/{id}` — Detalhes completos do lead (incluindo endereço, origem e responsável).
- `POST /api/leads` — Cria novo lead.
- `PUT /api/leads/{id}` — Atualiza lead completo (e registra mudança de status / conversão).
- `PATCH /api/leads/{id}/status` — Atualiza apenas o status do lead (`0..5`, ideal para Kanban).
- `DELETE /api/leads/{id}` — Remove lead.
- `GET /api/leads/export` — Exporta leads em CSV.
- `GET /api/leads/import-template` — Baixa modelo CSV para importação.
- `POST /api/leads/import` — Importa leads via arquivo CSV (`multipart/form-data`).

## Tarefas, Ações & Interações
- `GET /api/tasks/lead/{leadId}` — Lista tarefas/ações do lead.
- `POST /api/tasks` | `PUT /api/tasks/{id}` | `DELETE /api/tasks/{id}` — CRUD de tarefas.
- `GET /api/actions/by-lead/{leadId}` | `GET /api/actions/by-date` | `POST /api/actions` | `PUT /api/actions/{id}` | `DELETE /api/actions/{id}`
- `POST /api/actions/{actionId}/complete/step-1|step-2|step-3` — Conclusão em 3 etapas.
- `GET /api/interactions/lead/{leadId}` | `POST /api/interactions/lead/{leadId}` — Histórico de interações.

## Agenda & Compromissos
- `GET /api/calendar` / `GET /api/calendar/events?month=&year=` — Lista eventos da agenda (ações + agendamentos).
- `POST /api/calendar` / `POST /api/calendar/events` — Cria evento na agenda.
- `PUT /api/calendar/{id}` | `DELETE /api/calendar/{id}` — Atualiza/remove evento.
- `GET /api/calendar/daily` | `GET /api/calendar/overdue` — Visão diária e atrasados.
- `GET /api/appointments/by-lead/{leadId}` | `POST /api/appointments` | `POST /api/appointments/{id}/attendance`

## Oportunidades, Clientes Convertidos & Propostas
- `GET /api/opportunities/by-lead/{leadId}` | `POST /api/opportunities` | `PUT /api/opportunities/{id}`
- `GET /api/converted-clients/by-lead/{leadId}` | `POST /api/converted-clients` | `PUT /api/converted-clients/{id}`
- `GET /api/proposals` | `GET /api/proposals/lead/{leadId}` | `GET /api/leads/{leadId}/proposals`
- `POST /api/proposals` | `POST /api/leads/{leadId}/proposals` | `PUT /api/proposals/{id}` | `PUT /api/proposals/{id}/status` | `GET /api/proposals/{id}/pdf` | `DELETE /api/proposals/{id}`

## Dashboard, Metas, Relatórios & IA
- `GET /api/dashboard/overview` | `statistics` | `leads-over-time` | `performance-by-source` | `recent-leads` | `upcoming-tasks` | `admin-statistics`
- `GET /api/goals/user/{userId}` | `team` | `user/list` | `team/list` | `funnel` | `history` | `ranking` | `origin-performance` | `insights` | `report` | `audit`
- `POST /api/goals/save` | `PUT /api/goals/{id}` | `DELETE /api/goals/{id}`
- `GET /api/reports/funnel` | `funnel/compare` | `sales-by-city` | `performance-by-source` | `performance-by-user` | `insights` | `map` | `timeline` | `admin` | `team-performance` | `campaign-performance` | `conversion-indicators` | `user-history/{userId}` | `user-sources/{userId}`
- `GET /api/insights/overview?days=30`
- `GET /api/chatbot/conversations` | `GET /api/chatbot/messages/{conversationId}` | `POST /api/chatbot/send` | `POST /api/chatbot/converse`

## Network, Arquivos, Notificações, Usuários & Empresa
- `GET/POST/PUT/DELETE /api/network`
- `GET /api/files` | `GET /api/files/lead/{leadId}` | `POST /api/files/upload` | `POST /api/files/upload/{leadId}` | `GET /api/files/{id}/download` | `DELETE /api/files/{id}`
- `GET /api/notifications` | `POST /api/notifications/{id}/read` | `DELETE /api/notifications/{id}`
- `GET /api/users` | `GET /api/users/{id}` | `PUT /api/users/{id}` | `DELETE /api/users/{id}` | `PUT /api/users/update-email` | `PUT /api/users/update-password`
- `GET /api/sources` (alias `/api/lead-sources`)
- `GET/PUT /api/company`
- `GET /api/userpreferences/{userId}` | `POST /api/userpreferences`

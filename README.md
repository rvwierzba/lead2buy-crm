# Lead2Buy CRM  
Plataforma Inteligente de Gestão de Leads, Oportunidades e Clientes

O Lead2Buy CRM é uma plataforma completa para gestão comercial, construída com ASP.NET Core no back‑end e Vue.js no front‑end.  
Ela oferece um fluxo completo de acompanhamento de leads, oportunidades e clientes convertidos, incluindo:

- Agendamentos  
- Follow‑ups  
- Temperatura do lead  
- Conclusão de ações em múltiplas etapas  
- Calendário de ações  
- Dashboard com métricas  
- Responsáveis e distribuição de contatos  
- Histórico de interações  
- Origem dinâmica  
- Upsell  
- Atrasados por responsável  
- Notificações em tempo real  

---

# Tecnologias Principais

## Back‑end (API em ASP.NET Core)
- ASP.NET Core 10  
- Entity Framework Core 9  
- PostgreSQL  
- Redis (fila + cache)  
- SignalR (tempo real)  
- JWT (autenticação)  
- OCR (processamento assíncrono)  
- Migrations automáticas  
- Arquitetura em camadas  
  - Controllers  
  - Services  
  - Repositories  
  - Domain  

## Front‑end (Vue.js)
- Vue.js 3  
- Pinia (estado global)  
- Vue Router  
- Axios  
- Componentes modulares  
- Modais multi‑etapas  
- Calendário interativo  
- Dashboard com gráficos  
- UI responsiva e moderna  

---

# Estrutura do Projeto
/backend
/Controllers
/Services
/Repositories
/Domain
/DTOs
/Enums
/Migrations
Program.cs
appsettings.json

/frontend
/src
/components
/views
/stores
/services
/router
App.vue
main.js

Código

---

# Funcionalidades do CRM

## Gestão de Leads
- Cadastro completo  
- Origem dinâmica  
- Temperatura (Frio, Morno, Quente)  
- Tipo de interação  
- Observações  
- Histórico  

## Oportunidades
- Data da proposta  
- Ticket médio  
- Observações  
- Agendamento  
- Endereço  

## Clientes Convertidos
- Data de fechamento  
- Valor pago  
- Ticket  
- Observações  

## Ações e Follow‑ups
- Conclusão de ação em 3 etapas  
- Agendamento da próxima ação  
- Mudança de responsável  
- Follow‑up automático  
- Registro de comparecimento  

## Calendário de Ações
- Visão por dia  
- Ações por responsável  
- Temperatura  
- Status  
- Atrasados  

## Dashboard
- Total de contatos  
- Leads  
- Oportunidades  
- Convertidos  
- Gráficos  
- Insights  

---

# Como Rodar Localmente

## Back‑end
```bash
cd backend
dotnet restore
dotnet run
API disponível em: http://localhost:5000
```
##Front‑end
```bash
cd frontend
npm install
npm run dev
Front disponível em: http://localhost:5173
```
##CI/CD (GitHub Actions)
Build e testes automáticos do back‑end

-Build e testes do front‑end

-Deploy automatizado para VPS

-Deploy em Produção (VPS + Nginx + SSL)
API rodando como serviço systemd

-Front‑end servido via Nginx

-Certificado SSL via Let’s Encrypt

-Proxy reverso para API e SignalR

##Contribuição
-Commits seguindo Conventional Commits

-Pull requests com descrição clara

-Issues organizadas por módulo

##Licença
-Projeto privado — uso interno.




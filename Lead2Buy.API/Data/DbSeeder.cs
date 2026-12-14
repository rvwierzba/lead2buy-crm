using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Data
{
    /// <summary>
    /// Popula o banco de dados com dados iniciais de demonstração quando vazio.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Users.AnyAsync())
                return;

            var now = DateTime.UtcNow;
            var currentPeriod = now.ToString("yyyy-MM");

            // 1. Empresa
            var company = new Company
            {
                Id = Guid.NewGuid(),
                Name = "Lead2Buy Demo Tech",
                NormalizedName = "lead2buy demo tech",
                Email = "contato@lead2buy.com.br",
                Phone = "(11) 99999-0000",
                Cep = "01310-100",
                Street = "Av. Paulista",
                Number = "1000",
                Neighborhood = "Bela Vista",
                City = "São Paulo",
                State = "SP",
                UpdatedAt = now
            };
            db.Companies.Add(company);

            // 2. Usuários
            var admin = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Rafael Mendes",
                CompanyName = company.Name,
                Email = "admin@lead2buy.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true,
                CompanyId = company.Id,
                CreatedAt = now.AddDays(-60)
            };

            var carlos = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Carlos Silva",
                CompanyName = company.Name,
                Email = "carlos@lead2buy.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role = UserRole.User,
                IsActive = true,
                CompanyId = company.Id,
                CreatedAt = now.AddDays(-45)
            };

            var mariana = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Mariana Costa",
                CompanyName = company.Name,
                Email = "mariana@lead2buy.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role = UserRole.User,
                IsActive = true,
                CompanyId = company.Id,
                CreatedAt = now.AddDays(-30)
            };

            db.Users.AddRange(admin, carlos, mariana);

            // 3. Origens (LeadSources)
            var srcGoogle = new LeadSource { Id = Guid.NewGuid(), Name = "Google Ads", IsActive = true };
            var srcMeta = new LeadSource { Id = Guid.NewGuid(), Name = "Meta Ads", IsActive = true };
            var srcIndicacao = new LeadSource { Id = Guid.NewGuid(), Name = "Indicação", IsActive = true };
            var srcLinkedin = new LeadSource { Id = Guid.NewGuid(), Name = "LinkedIn", IsActive = true };
            var srcOrganico = new LeadSource { Id = Guid.NewGuid(), Name = "Site Orgânico", IsActive = true };

            db.LeadSources.AddRange(srcGoogle, srcMeta, srcIndicacao, srcLinkedin, srcOrganico);

            // 4. Leads
            var leads = new List<Lead>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Lucas Oliveira",
                    Phone = "(11) 98765-4321",
                    Email = "lucas@alphaenergia.com.br",
                    Company = "Alpha Energia Solar",
                    Gender = "M",
                    SourceId = srcGoogle.Id,
                    ResponsibleUserId = carlos.Id,
                    Status = LeadStatus.Venda,
                    Temperature = LeadTemperature.Hot,
                    NextActionDate = now.AddDays(5),
                    Notes = "Contrato anual fechado com pacote enterprise.",
                    CreatedAt = now.AddDays(-20),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "04543-011", Street = "Av. Juscelino Kubitschek", Number = "500", Neighborhood = "Itaim Bibi", City = "São Paulo", State = "SP" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Fernanda Souza",
                    Phone = "(21) 99123-4567",
                    Email = "fernanda@inovamed.com.br",
                    Company = "InovaMed Clínicas",
                    Gender = "F",
                    SourceId = srcIndicacao.Id,
                    ResponsibleUserId = mariana.Id,
                    Status = LeadStatus.Venda,
                    Temperature = LeadTemperature.Hot,
                    NextActionDate = now.AddDays(7),
                    Notes = "Fechou plano multi-unidades.",
                    CreatedAt = now.AddDays(-18),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "22041-001", Street = "Av. Atlântica", Number = "1200", Neighborhood = "Copacabana", City = "Rio de Janeiro", State = "RJ" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Bruno Ferreira",
                    Phone = "(31) 98888-1122",
                    Email = "bruno@bhlogistica.com.br",
                    Company = "BH Logística Express",
                    Gender = "M",
                    SourceId = srcLinkedin.Id,
                    ResponsibleUserId = carlos.Id,
                    Status = LeadStatus.Venda,
                    Temperature = LeadTemperature.Hot,
                    Notes = "Venda concluída via outbound.",
                    CreatedAt = now.AddDays(-14),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "30130-000", Street = "Av. Afonso Pena", Number = "800", Neighborhood = "Centro", City = "Belo Horizonte", State = "MG" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Camila Ribeiro",
                    Phone = "(41) 99654-3210",
                    Email = "camila@sulvarejo.com.br",
                    Company = "Sul Varejo Digital",
                    Gender = "F",
                    SourceId = srcMeta.Id,
                    ResponsibleUserId = mariana.Id,
                    Status = LeadStatus.Oportunidade,
                    Temperature = LeadTemperature.Hot,
                    NextActionDate = now.Date.AddHours(15),
                    Notes = "Proposta enviada, aguardando aprovação da diretoria.",
                    CreatedAt = now.AddDays(-10),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "80010-000", Street = "Rua XV de Novembro", Number = "300", Neighborhood = "Centro", City = "Curitiba", State = "PR" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Eduardo Santos",
                    Phone = "(48) 99777-8899",
                    Email = "eduardo@floripatech.io",
                    Company = "Floripa Tech Hub",
                    Gender = "M",
                    SourceId = srcGoogle.Id,
                    ResponsibleUserId = carlos.Id,
                    Status = LeadStatus.Oportunidade,
                    Temperature = LeadTemperature.Warm,
                    NextActionDate = now.AddDays(1),
                    Notes = "Interessado em integração via API.",
                    CreatedAt = now.AddDays(-8),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "88015-100", Street = "Av. Beira Mar Norte", Number = "210", Neighborhood = "Centro", City = "Florianópolis", State = "SC" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Juliana Almeida",
                    Phone = "(11) 98111-2233",
                    Email = "juliana@verticearq.com.br",
                    Company = "Vértice Arquitetura",
                    Gender = "F",
                    SourceId = srcOrganico.Id,
                    ResponsibleUserId = mariana.Id,
                    Status = LeadStatus.FollowUp,
                    Temperature = LeadTemperature.Warm,
                    NextActionDate = now.AddDays(-1), // Atrasado para demonstrar alerta
                    Notes = "Solicitou retorno após reunião de sócios.",
                    CreatedAt = now.AddDays(-6),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "01451-000", Street = "Av. Brig. Faria Lima", Number = "1800", Neighborhood = "Pinheiros", City = "São Paulo", State = "SP" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Rodrigo Martins",
                    Phone = "(11) 97222-3344",
                    Email = "rodrigo@martinsagro.com.br",
                    Company = "Martins Agro",
                    Gender = "M",
                    SourceId = srcIndicacao.Id,
                    ResponsibleUserId = admin.Id,
                    Status = LeadStatus.Contato,
                    Temperature = LeadTemperature.Warm,
                    NextActionDate = now.Date.AddHours(16),
                    Notes = "Primeiro contato realizado por telefone.",
                    CreatedAt = now.AddDays(-4),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "13010-000", Street = "Av. Francisco Glicério", Number = "900", Neighborhood = "Centro", City = "Campinas", State = "SP" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Patrícia Lima",
                    Phone = "(21) 98333-4455",
                    Email = "patricia@estudiolima.com",
                    Company = "Estúdio Lima",
                    Gender = "F",
                    SourceId = srcMeta.Id,
                    ResponsibleUserId = carlos.Id,
                    Status = LeadStatus.Novo,
                    Temperature = LeadTemperature.Cold,
                    NextActionDate = now.AddDays(2),
                    Notes = "Lead captado via campanha de e-book.",
                    CreatedAt = now.AddDays(-2),
                    Address = new Address { Id = Guid.NewGuid(), Cep = "20010-000", Street = "Av. Rio Branco", Number = "150", Neighborhood = "Centro", City = "Rio de Janeiro", State = "RJ" }
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Thiago Pereira",
                    Phone = "(11) 96444-5566",
                    Email = "thiago@novaconstrutora.com.br",
                    Company = "Nova Construtora",
                    Gender = "M",
                    SourceId = srcLinkedin.Id,
                    ResponsibleUserId = mariana.Id,
                    Status = LeadStatus.Novo,
                    Temperature = LeadTemperature.Hot,
                    NextActionDate = now.Date.AddHours(17),
                    Notes = "Pediu demonstração urgente.",
                    CreatedAt = now.AddDays(-1)
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Aline Rocha",
                    Phone = "(51) 99555-6677",
                    Email = "aline@rochacontabil.com.br",
                    Company = "Rocha Contabilidade",
                    Gender = "F",
                    SourceId = srcGoogle.Id,
                    ResponsibleUserId = carlos.Id,
                    Status = LeadStatus.Perdido,
                    Temperature = LeadTemperature.Cold,
                    Notes = "Optou por postergar projeto para o próximo trimestre.",
                    CreatedAt = now.AddDays(-25)
                }
            };

            db.Leads.AddRange(leads);

            // 5. Oportunidades & Clientes Convertidos
            db.Opportunities.AddRange(
                new Opportunity { Id = Guid.NewGuid(), LeadId = leads[0].Id, ProposalDate = now.AddDays(-22), TicketValue = 18500m, Notes = "Plano Enterprise Anual" },
                new Opportunity { Id = Guid.NewGuid(), LeadId = leads[1].Id, ProposalDate = now.AddDays(-19), TicketValue = 12000m, Notes = "Plano Multi-clínicas" },
                new Opportunity { Id = Guid.NewGuid(), LeadId = leads[2].Id, ProposalDate = now.AddDays(-15), TicketValue = 9500m, Notes = "Operação Logística" },
                new Opportunity { Id = Guid.NewGuid(), LeadId = leads[3].Id, ProposalDate = now.AddDays(-5), TicketValue = 14800m, Notes = "Proposta comercial enviada" },
                new Opportunity { Id = Guid.NewGuid(), LeadId = leads[4].Id, ProposalDate = now.AddDays(-3), TicketValue = 7900m, Notes = "Plano Pro + API" }
            );

            db.ConvertedClients.AddRange(
                new ConvertedClient { Id = Guid.NewGuid(), LeadId = leads[0].Id, ClosedAt = now.AddDays(-15), PaidValue = 18500m, TicketValue = 18500m, Notes = "Pagamento anual à vista" },
                new ConvertedClient { Id = Guid.NewGuid(), LeadId = leads[1].Id, ClosedAt = now.AddDays(-10), PaidValue = 12000m, TicketValue = 12000m, Notes = "Onboarding iniciado" },
                new ConvertedClient { Id = Guid.NewGuid(), LeadId = leads[2].Id, ClosedAt = now.AddDays(-7), PaidValue = 9500m, TicketValue = 9500m, Notes = "Contrato assinado" }
            );

            // 6. Propostas
            db.Proposals.AddRange(
                new Proposal { LeadId = leads[3].Id, Title = "Proposta CRM Enterprise - Sul Varejo", Description = "Licenciamento anual para 25 usuários com integração ERP.", Value = 14800m, Status = "Sent", ValidUntil = now.AddDays(15), CreatedAt = now.AddDays(-5) },
                new Proposal { LeadId = leads[4].Id, Title = "Proposta CRM Pro + API - Floripa Tech", Description = "Plano Pro com webhooks e automação de funil.", Value = 7900m, Status = "Draft", ValidUntil = now.AddDays(20), CreatedAt = now.AddDays(-2) },
                new Proposal { LeadId = leads[0].Id, Title = "Contrato Enterprise - Alpha Energia", Description = "Implantação completa e treinamento da equipe comercial.", Value = 18500m, Status = "Accepted", ValidUntil = now.AddDays(30), CreatedAt = now.AddDays(-22) }
            );

            // 7. Interações
            db.Interactions.AddRange(
                new Interaction { Id = Guid.NewGuid(), LeadId = leads[0].Id, Type = InteractionType.Call, Result = "Reunião de diagnóstico realizada com sucesso.", CreatedAt = now.AddDays(-19) },
                new Interaction { Id = Guid.NewGuid(), LeadId = leads[3].Id, Type = InteractionType.WhatsApp, Result = "Enviado link da proposta e agendada call de alinhamento.", CreatedAt = now.AddDays(-4) },
                new Interaction { Id = Guid.NewGuid(), LeadId = leads[5].Id, Type = InteractionType.Email, Result = "Enviado material comparativo de planos.", CreatedAt = now.AddDays(-3) },
                new Interaction { Id = Guid.NewGuid(), LeadId = leads[6].Id, Type = InteractionType.Call, Result = "Lead demonstrou interesse na automação de follow-up.", CreatedAt = now.AddDays(-2) }
            );

            // 8. Ações / Tarefas e Agendamentos
            db.Actions.AddRange(
                new ActionItem { Id = Guid.NewGuid(), LeadId = leads[3].Id, ResponsibleUserId = mariana.Id, Type = ActionType.FollowUp, Status = ActionStatus.Pending, ScheduledFor = now.Date.AddHours(14), Notes = "Confirmar recebimento da proposta com Camila", CreatedAt = now.AddDays(-2) },
                new ActionItem { Id = Guid.NewGuid(), LeadId = leads[4].Id, ResponsibleUserId = carlos.Id, Type = ActionType.ConfirmAppointment, Status = ActionStatus.Pending, ScheduledFor = now.Date.AddHours(16), Notes = "Confirmar demo técnica de API", CreatedAt = now.AddDays(-1) },
                new ActionItem { Id = Guid.NewGuid(), LeadId = leads[5].Id, ResponsibleUserId = mariana.Id, Type = ActionType.FollowUp, Status = ActionStatus.Pending, ScheduledFor = now.AddDays(-1), Notes = "Retornar ligação pendente (atrasada)", CreatedAt = now.AddDays(-4) },
                new ActionItem { Id = Guid.NewGuid(), LeadId = leads[0].Id, ResponsibleUserId = carlos.Id, Type = ActionType.Other, Status = ActionStatus.Completed, ScheduledFor = now.AddDays(-15), CompletedAt = now.AddDays(-15), Notes = "Fechamento final - contrato assinado", CreatedAt = now.AddDays(-17) }
            );

            db.Appointments.AddRange(
                new Appointment { Id = Guid.NewGuid(), LeadId = leads[3].Id, ResponsibleUserId = mariana.Id, ScheduledAt = now.Date.AddHours(15), Attended = null, CreatedAt = now.AddDays(-3) },
                new Appointment { Id = Guid.NewGuid(), LeadId = leads[8].Id, ResponsibleUserId = mariana.Id, ScheduledAt = now.Date.AddDays(1).AddHours(10), Attended = null, CreatedAt = now.AddDays(-1) }
            );

            // 9. Metas (Team + Users)
            db.Goals.AddRange(
                new Goal { Type = GoalType.Team, Period = currentPeriod, Leads = 30, Opportunities = 12, Converted = 6, Revenue = 60000m, ConversionRate = 20m, CreatedAt = now.AddDays(-10) },
                new Goal { Type = GoalType.Individual, UserId = admin.Id, Period = currentPeriod, Leads = 10, Opportunities = 4, Converted = 2, Revenue = 20000m, ConversionRate = 20m, CreatedAt = now.AddDays(-10) },
                new Goal { Type = GoalType.Individual, UserId = carlos.Id, Period = currentPeriod, Leads = 12, Opportunities = 5, Converted = 3, Revenue = 25000m, ConversionRate = 25m, CreatedAt = now.AddDays(-10) },
                new Goal { Type = GoalType.Individual, UserId = mariana.Id, Period = currentPeriod, Leads = 12, Opportunities = 5, Converted = 2, Revenue = 20000m, ConversionRate = 18m, CreatedAt = now.AddDays(-10) }
            );

            // 10. Network Contacts
            db.NetworkContacts.AddRange(
                new NetworkContact { CompanyId = company.Id, Name = "Beatriz Nogueira", Company = "Parceiros Cloud BR", Email = "beatriz@parceiroscloud.com", Phone = "(11) 99100-1000", Role = "Diretora de Parcerias", CreatedAt = now.AddDays(-12) },
                new NetworkContact { CompanyId = company.Id, Name = "Henrique Costa", Company = "Fintech PayFast", Email = "henrique@payfast.com.br", Phone = "(11) 99200-2000", Role = "Head Comercial", CreatedAt = now.AddDays(-5) }
            );

            // 11. Notificações
            db.Notifications.AddRange(
                new NotificationItem { UserId = admin.Id, Title = "Bem-vindo ao Lead2Buy CRM", Message = "Ambiente de demonstração carregado com dados iniciais.", Type = "success", IsRead = false, CreatedAt = now.AddMinutes(-30) },
                new NotificationItem { UserId = admin.Id, Title = "Follow-up atrasado", Message = "Juliana Almeida (Vértice Arquitetura) possui ação pendente.", Type = "warning", IsRead = false, CreatedAt = now.AddMinutes(-10) }
            );

            // 12. Conversa inicial do Chatbot IA
            var chat = new ChatConversation { UserId = admin.Id, Title = "Assistente Comercial IA", CreatedAt = now.AddHours(-1) };
            chat.Messages.Add(new ChatMessage
            {
                ConversationId = chat.Id,
                Sender = "assistant",
                Text = "Olá! Sou o assistente de IA do Lead2Buy CRM. Posso analisar seu funil, sugerir prioridades de follow-up ou resumir oportunidades abertas. Como posso ajudar?",
                CreatedAt = now.AddHours(-1)
            });
            db.ChatConversations.Add(chat);

            await db.SaveChangesAsync();
        }
    }
}

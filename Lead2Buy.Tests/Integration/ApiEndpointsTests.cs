using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Lead2Buy.Tests.Integration
{
    public class ApiEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ApiEndpointsTests(WebApplicationFactory<Program> factory)
        {
            var tempDb = Path.Combine(Path.GetTempPath(), $"lead2buy_test_{Guid.NewGuid():N}.db");
            Environment.SetEnvironmentVariable("DB_PROVIDER", "sqlite");
            Environment.SetEnvironmentVariable("ConnectionStrings__SqliteConnection", $"Data Source={tempDb}");
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
            });
        }

        private async Task<HttpClient> CreateAuthenticatedClientAsync()
        {
            var client = _factory.CreateClient();
            var loginRes = await client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "admin@lead2buy.com",
                password = "Admin@123"
            });
            loginRes.StatusCode.Should().Be(HttpStatusCode.OK);

            var payload = await loginRes.Content.ReadFromJsonAsync<JsonElement>();
            var token = payload.GetProperty("token").GetString();
            token.Should().NotBeNullOrWhiteSpace();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        [Fact]
        public async Task Health_Endpoint_Should_Return_Healthy()
        {
            var client = _factory.CreateClient();
            var res = await client.GetAsync("/api/health");
            res.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Login_With_Invalid_Password_Should_Return_Unauthorized()
        {
            var client = _factory.CreateClient();
            var res = await client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "admin@lead2buy.com",
                password = "WrongPassword!"
            });
            res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Authenticated_User_Should_Access_Core_CRM_Endpoints()
        {
            var client = await CreateAuthenticatedClientAsync();

            (await client.GetAsync("/api/auth/me")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/leads")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/leads/export")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/dashboard/overview")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/dashboard/statistics")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/dashboard/recent-leads")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/dashboard/upcoming-tasks")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/calendar/events")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/network")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/proposals")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/notifications")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/insights/overview?days=30")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/goals/funnel")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/goals/ranking")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/reports/admin")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/reports/funnel")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/sources")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/lead-sources")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await client.GetAsync("/api/users")).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Lead_And_Related_Workflows_Should_Persist_And_Return_Data()
        {
            var client = await CreateAuthenticatedClientAsync();

            // Create Lead
            var createLeadRes = await client.PostAsJsonAsync("/api/leads", new
            {
                name = "Cliente Teste E2E",
                phone = "(11) 99999-1234",
                email = "e2e@cliente.com",
                company = "Empresa E2E",
                status = 0
            });
            createLeadRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var leadJson = await createLeadRes.Content.ReadFromJsonAsync<JsonElement>();
            var leadId = leadJson.GetProperty("id").GetGuid();

            // Patch Status
            var patchRes = await client.PatchAsJsonAsync($"/api/leads/{leadId}/status", new { status = 2 });
            patchRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // Add Interaction
            var interactionRes = await client.PostAsJsonAsync($"/api/interactions/lead/{leadId}", new
            {
                type = 0,
                result = "Ligação inicial concluída"
            });
            interactionRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // Add Task
            var taskRes = await client.PostAsJsonAsync("/api/tasks", new
            {
                leadId,
                title = "Enviar proposta",
                dueDate = DateTime.UtcNow.AddDays(2)
            });
            taskRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // Add Proposal
            var proposalRes = await client.PostAsJsonAsync($"/api/leads/{leadId}/proposals", new
            {
                title = "Proposta Teste",
                value = 5000m,
                description = "Escopo inicial"
            });
            proposalRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // Chatbot send
            var chatRes = await client.PostAsJsonAsync("/api/chatbot/send", new
            {
                text = "Como está o funil de vendas?"
            });
            chatRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var chatJson = await chatRes.Content.ReadFromJsonAsync<JsonElement>();
            chatJson.GetProperty("reply").GetString().Should().NotBeNullOrWhiteSpace();
        }
    }
}

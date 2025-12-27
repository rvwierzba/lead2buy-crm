using Lead2Buy.API.DTOs.Companies;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/company")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companies;

        public CompanyController(ICompanyService companies)
        {
            _companies = companies;
        }

        // ============================================================
        // GET: api/company
        // Qualquer usuário logado pode visualizar as configurações da empresa
        // ============================================================
        [HttpGet]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> Get()
        {
            var userId = GetUserId();
            var company = await _companies.GetByUserIdAsync(userId);

            if (company == null)
                return NotFound();

            return Ok(company);
        }

        // ============================================================
        // PUT: api/company
        // Somente Admin pode atualizar as configurações da empresa
        // ============================================================
        [HttpPut]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update([FromBody] UpdateCompanyDto dto)
        {
            var userId = GetUserId();
            await _companies.UpdateByUserIdAsync(userId, dto);

            return Ok(new { message = "Configurações da empresa atualizadas com sucesso." });
        }

        // ============================================================
        // MÉTODO AUXILIAR PARA PEGAR O ID DO USUÁRIO LOGADO
        // ============================================================
        private Guid GetUserId()
        {
            // O AuthService agora envia o claim "nameid" (ClaimTypes.NameIdentifier)
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                throw new Exception("Não foi possível identificar o usuário logado.");

            return Guid.Parse(claim.Value);
        }
    }
}

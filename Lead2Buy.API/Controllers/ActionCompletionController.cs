using System;
using Lead2Buy.API.DTOs.Actions.Completion;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/actions/{actionId:guid}/complete")]
    [Authorize(Policy = "UserOrAdmin")]
    public class ActionCompletionController : ControllerBase
    {
        private readonly IActionCompletionService _completion;

        public ActionCompletionController(IActionCompletionService completion)
        {
            _completion = completion;
        }

        [HttpPost("step-1")]
        public async Task<IActionResult> Step1(Guid actionId, ActionCompleteStep1Dto dto)
        {
            await _completion.CompleteStep1Async(actionId, dto);
            return Ok();
        }

        [HttpPost("step-2")]
        public async Task<IActionResult> Step2(Guid actionId, ActionCompleteStep2Dto dto)
        {
            await _completion.CompleteStep2Async(actionId, dto);
            return Ok();
        }

        [HttpPost("step-3")]
        public async Task<IActionResult> Step3(Guid actionId, ActionCompleteStep3Dto dto)
        {
            await _completion.CompleteStep3Async(actionId, dto);
            return Ok();
        }
    }
}

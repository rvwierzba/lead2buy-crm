using System;
using Lead2Buy.API.DTOs.Actions.Completion;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IActionCompletionService
    {
        Task CompleteStep1Async(Guid actionId, ActionCompleteStep1Dto dto);
        Task CompleteStep2Async(Guid actionId, ActionCompleteStep2Dto dto);
        Task CompleteStep3Async(Guid actionId, ActionCompleteStep3Dto dto);
    }
}

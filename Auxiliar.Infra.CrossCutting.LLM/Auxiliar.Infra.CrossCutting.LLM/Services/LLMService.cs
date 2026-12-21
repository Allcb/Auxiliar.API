using Auxiliar.Infra.CrossCutting.LLM.Models;

namespace Auxiliar.Infra.CrossCutting.LLM.Services
{
    public interface ILLMService
    {
        Task<LLMResponse> GenerateAsync(string systemPrompt, AgentContext context, CancellationToken cancellationToken = default);
    }
}

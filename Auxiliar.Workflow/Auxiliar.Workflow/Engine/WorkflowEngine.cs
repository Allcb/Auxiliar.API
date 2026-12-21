using Auxiliar.Domain.Core.Enum;
using Auxiliar.Domain.Core.Models;
using Auxiliar.Domain.Interfaces.Workflow;
using Auxiliar.Infra.CrossCutting.Bus.EventBus;
using Auxiliar.Infra.CrossCutting.LLM.Models;
using Auxiliar.Infra.CrossCutting.LLM.Services;
using Auxiliar.Workflow.Events;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Auxiliar.Workflow.Engine
{
    public interface IWorkflowEngine
    {
        Task<Execution> StartExecutionAsync(string input, Guid userId);

        Task<Step> ExecuteAgentStepAsync(Guid executionId, Guid agentId);

        Task<Execution> CompleteExecutionAsync(Guid executionId);

        Task<Execution> FailExecutionAsync(Guid executionId, string errorMessage);
    }

    public class WorkflowEngine : IWorkflowEngine
    {
        private readonly IExecutionContext _context;
        private readonly ILLMService _llmService;
        private readonly IEventBus _eventBus;

        public WorkflowEngine(IExecutionContext context, ILLMService llmService, IEventBus eventBus)
        {
            _context = context;
            _llmService = llmService;
            _eventBus = eventBus;
        }

        public async Task<Execution> StartExecutionAsync(string input, Guid userId)
        {
            Execution execution = new(userId, input);
            execution.MarkAsRunning();

            await _context.Executions.AddAsync(execution);
            await _context.SaveChangesAsync();

            await _eventBus.PublishAsync(new ExecutionStartedEvent(execution.Id));
            return execution;
        }

        public async Task<Step> ExecuteAgentStepAsync(Guid executionId, Guid agentId)
        {
            Execution execution = await _context.Executions.GetWithAgentsAsync(executionId)
                                  ?? throw new InvalidOperationException($"Execução {executionId} não encontrada.");

            Agent agent = await _context.Agents.GetByIdAsync(agentId)
                          ?? throw new InvalidOperationException($"Agente {agentId} não encontrado.");

            // Preparar contexto para o agente
            AgentContext agentContext = await BuildAgentContextAsync(execution);

            // Chamar LLM com o prompt do agente
            LLMResponse llmResponse = await _llmService.GenerateAsync(agent.SystemPrompt, agentContext);

            // Processar resposta e gerar artefato
            ArtifactTypeEnum artifactType = DetectArtifactType(llmResponse);

            Artifact artifact = new(executionId: executionId,
                                    agentId: agentId,
                                    type: artifactType,
                                    content: llmResponse.Content,
                                    fileName: GenerateFileName(agent, execution, artifactType),
                                    contentType: GetContentType(artifactType));

            Step step = new(executionId, agentId, artifact.Id, StepStatusEnum.Completed);

            await _context.Artifacts.AddAsync(artifact);
            await _context.Steps.AddAsync(step);
            await _context.SaveChangesAsync();

            await _eventBus.PublishAsync(new AgentStepCompletedEvent(executionId, agentId, artifact.Id));

            return step;
        }

        public async Task<Execution> CompleteExecutionAsync(Guid executionId)
        {
            Execution execution = await _context.Executions.GetByIdAsync(executionId)
                                  ?? throw new InvalidOperationException($"Execução {executionId} não encontrada.");

            execution.Complete();

            await _context.Executions.UpdateAsync(execution);
            await _context.SaveChangesAsync();

            await _eventBus.PublishAsync(new ExecutionCompletedEvent(executionId));
            return execution;
        }

        public async Task<Execution> FailExecutionAsync(Guid executionId, string errorMessage)
        {
            Execution execution = await _context.Executions.GetByIdAsync(executionId)
                                  ?? throw new InvalidOperationException($"Execução {executionId} não encontrada.");

            execution.Fail(errorMessage);

            await _context.Executions.UpdateAsync(execution);
            await _context.SaveChangesAsync();

            await _eventBus.PublishAsync(new ExecutionFailedEvent(executionId, errorMessage));
            return execution;
        }

        #region Metodos Privados

        private async Task<AgentContext> BuildAgentContextAsync(Execution execution)
        {
            IReadOnlyList<Artifact> artifacts = await _context.Artifacts.GetByExecutionIdAsync(execution.Id);
            Dictionary<Guid, string> agentNames = execution.Steps.Where(step => step.Agent is not null)
                                                                 .GroupBy(step => step.AgentId)
                                                                 .ToDictionary(group => group.Key, group => group.First().Agent.Name);

            return new AgentContext
            {
                ExecutionId = execution.Id,
                InputCommand = execution.InputCommand,
                PreviousArtifacts = artifacts.Select(artifact => new PreviousArtifact(AgentName: agentNames.TryGetValue(artifact.AgentId, out string name) ? name : artifact.AgentId.ToString(),
                                                                                      FileName: artifact.FileName,
                                                                                      Content: artifact.Content))
                                             .ToList()
            };
        }

        private static ArtifactTypeEnum DetectArtifactType(LLMResponse response)
        {
            string content = response.Content?.TrimStart() ?? string.Empty;

            if (content.StartsWith("```csharp", StringComparison.OrdinalIgnoreCase) || content.StartsWith("```cs", StringComparison.OrdinalIgnoreCase))
                return ArtifactTypeEnum.CSharpCode;

            if (content.StartsWith("```typescript", StringComparison.OrdinalIgnoreCase) || content.StartsWith("```ts", StringComparison.OrdinalIgnoreCase))
                return ArtifactTypeEnum.TypeScriptCode;

            if (content.StartsWith("```sql", StringComparison.OrdinalIgnoreCase))
                return ArtifactTypeEnum.SQL;

            if (content.StartsWith("```mermaid", StringComparison.OrdinalIgnoreCase) || content.StartsWith("@startuml", StringComparison.OrdinalIgnoreCase))
                return ArtifactTypeEnum.Diagram;

            if (content.StartsWith("{") || content.StartsWith("["))
            {
                try
                {
                    using JsonDocument _ = JsonDocument.Parse(content);
                    return ArtifactTypeEnum.JSON;
                }
                catch (JsonException)
                {
                }
            }

            return ArtifactTypeEnum.Markdown;
        }

        private static string GenerateFileName(Agent agent, Execution execution, ArtifactTypeEnum type)
        {
            string extension = type switch
            {
                ArtifactTypeEnum.JSON => "json",
                ArtifactTypeEnum.CSharpCode => "cs",
                ArtifactTypeEnum.TypeScriptCode => "ts",
                ArtifactTypeEnum.SQL => "sql",
                ArtifactTypeEnum.Diagram => "mmd",
                ArtifactTypeEnum.Markdown => "md",
                _ => "txt"
            };

            string agentSlug = Regex.Replace(agent.Name ?? "agente", "[^a-zA-Z0-9]+", "-").Trim('-').ToLowerInvariant();

            return $"{agent.Order:D2}-{agentSlug}-{execution.Id.ToString()[..8]}.{extension}";
        }

        private static string GetContentType(ArtifactTypeEnum type) => type switch
        {
            ArtifactTypeEnum.JSON => "application/json",
            ArtifactTypeEnum.Markdown => "text/markdown",
            _ => "text/plain"
        };

        #endregion Metodos Privados
    }
}

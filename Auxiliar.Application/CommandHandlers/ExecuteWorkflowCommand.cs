using Auxiliar.Domain.Core.Enum;
using Auxiliar.Domain.Core.Models;
using Auxiliar.Domain.Interfaces.Workflow;
using Auxiliar.Workflow.Engine;
using MediatR;

namespace Auxiliar.Application.CommandHandlers
{
    #region Respostas

    public record ExecutionResponse(Guid ExecutionId, ExecutionStatusEnum Status, string ErrorMessage = null);

    public record AgentResponse(Guid Id, string Name, string Role, string SystemPrompt, int Order)
    {
        public AgentResponse(Agent agent)
            : this(agent.Id, agent.Name, agent.Role, agent.SystemPrompt, agent.Order)
        {
        }
    }

    #endregion Respostas

    #region ExecuteWorkflow

    public record ExecuteWorkflowCommand : IRequest<ExecutionResponse>
    {
        public string Input { get; init; }
        public Guid UserId { get; init; }
    }

    public class ExecuteWorkflowCommandHandler : IRequestHandler<ExecuteWorkflowCommand, ExecutionResponse>
    {
        private readonly IWorkflowEngine _workflowEngine;
        private readonly IExecutionContext _context;

        public ExecuteWorkflowCommandHandler(IWorkflowEngine workflowEngine, IExecutionContext context)
        {
            _workflowEngine = workflowEngine;
            _context = context;
        }

        public async Task<ExecutionResponse> Handle(ExecuteWorkflowCommand request, CancellationToken cancellationToken)
        {
            Execution execution = await _workflowEngine.StartExecutionAsync(request.Input, request.UserId);

            try
            {
                // Executa cada agente ativo em sequência, na ordem definida
                IReadOnlyList<Agent> agents = await _context.Agents.GetActiveAgentsOrderedAsync();

                foreach (Agent agent in agents)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await _workflowEngine.ExecuteAgentStepAsync(execution.Id, agent.Id);
                }

                execution = await _workflowEngine.CompleteExecutionAsync(execution.Id);
            }
            catch (Exception ex)
            {
                execution = await _workflowEngine.FailExecutionAsync(execution.Id, ex.Message);
            }

            return new ExecutionResponse(execution.Id, execution.Status, execution.ErrorMessage);
        }
    }

    #endregion ExecuteWorkflow

    #region UpdateAgentPrompt

    public record UpdateAgentPromptCommand : IRequest<AgentResponse>
    {
        public Guid AgentId { get; init; }
        public string SystemPrompt { get; init; }
    }

    public class UpdateAgentPromptCommandHandler : IRequestHandler<UpdateAgentPromptCommand, AgentResponse>
    {
        private readonly IExecutionContext _context;

        public UpdateAgentPromptCommandHandler(IExecutionContext context)
        {
            _context = context;
        }

        public async Task<AgentResponse> Handle(UpdateAgentPromptCommand request, CancellationToken cancellationToken)
        {
            Agent agent = await _context.Agents.GetByIdAsync(request.AgentId)
                          ?? throw new KeyNotFoundException($"Agente {request.AgentId} não encontrado.");

            agent.UpdateSystemPrompt(request.SystemPrompt);

            await _context.Agents.UpdateAsync(agent);
            await _context.SaveChangesAsync(cancellationToken);

            return new AgentResponse(agent);
        }
    }

    #endregion UpdateAgentPrompt
}

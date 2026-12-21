using Auxiliar.Domain.Core.Models;
using Auxiliar.Domain.Interfaces.Workflow;
using Auxiliar.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auxiliar.Infra.Data.Repositories
{
    public class AgentRepository : IAgentRepository
    {
        private readonly AuxiliarContext _context;

        public AgentRepository(AuxiliarContext context)
        {
            _context = context;
        }

        public Task<Agent> GetByIdAsync(Guid agentId)
        {
            return _context.Agents.FirstOrDefaultAsync(agent => agent.Id == agentId);
        }

        public async Task<IReadOnlyList<Agent>> GetActiveAgentsOrderedAsync()
        {
            return await _context.Agents.Where(agent => agent.Ativo)
                                        .OrderBy(agent => agent.Order)
                                        .ToListAsync();
        }

        public Task UpdateAsync(Agent agent)
        {
            _context.Agents.Update(agent);
            return Task.CompletedTask;
        }
    }

    public class ExecutionRepository : IExecutionRepository
    {
        private readonly AuxiliarContext _context;

        public ExecutionRepository(AuxiliarContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Execution execution)
        {
            await _context.Executions.AddAsync(execution);
        }

        public Task<Execution> GetByIdAsync(Guid executionId)
        {
            return _context.Executions.FirstOrDefaultAsync(execution => execution.Id == executionId);
        }

        public Task<Execution> GetWithAgentsAsync(Guid executionId)
        {
            return _context.Executions.Include(execution => execution.Steps)
                                          .ThenInclude(step => step.Agent)
                                      .Include(execution => execution.Artifacts)
                                          .ThenInclude(artifact => artifact.Agent)
                                      .AsSplitQuery()
                                      .FirstOrDefaultAsync(execution => execution.Id == executionId);
        }

        public Task UpdateAsync(Execution execution)
        {
            _context.Executions.Update(execution);
            return Task.CompletedTask;
        }
    }

    public class ArtifactRepository : IArtifactRepository
    {
        private readonly AuxiliarContext _context;

        public ArtifactRepository(AuxiliarContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Artifact artifact)
        {
            await _context.Artifacts.AddAsync(artifact);
        }

        public async Task<IReadOnlyList<Artifact>> GetByExecutionIdAsync(Guid executionId)
        {
            return await _context.Artifacts.Where(artifact => artifact.ExecutionId == executionId)
                                           .OrderBy(artifact => artifact.DataCriacao)
                                           .ToListAsync();
        }
    }

    public class StepRepository : IStepRepository
    {
        private readonly AuxiliarContext _context;

        public StepRepository(AuxiliarContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Step step)
        {
            await _context.Steps.AddAsync(step);
        }
    }

    public class WorkflowExecutionContext : IExecutionContext
    {
        private readonly AuxiliarContext _context;

        public WorkflowExecutionContext(AuxiliarContext context,
                                        IAgentRepository agents,
                                        IExecutionRepository executions,
                                        IArtifactRepository artifacts,
                                        IStepRepository steps)
        {
            _context = context;
            Agents = agents;
            Executions = executions;
            Artifacts = artifacts;
            Steps = steps;
        }

        public IAgentRepository Agents { get; }

        public IExecutionRepository Executions { get; }

        public IArtifactRepository Artifacts { get; }

        public IStepRepository Steps { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}

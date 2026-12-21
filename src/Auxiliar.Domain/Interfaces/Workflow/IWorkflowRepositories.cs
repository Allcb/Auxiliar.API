using Auxiliar.Domain.Core.Models;

namespace Auxiliar.Domain.Interfaces.Workflow
{
    public interface IAgentRepository
    {
        Task<Agent> GetByIdAsync(Guid agentId);

        Task<IReadOnlyList<Agent>> GetActiveAgentsOrderedAsync();

        Task UpdateAsync(Agent agent);
    }

    public interface IExecutionRepository
    {
        Task AddAsync(Execution execution);

        Task<Execution> GetByIdAsync(Guid executionId);

        Task<Execution> GetWithAgentsAsync(Guid executionId);

        Task UpdateAsync(Execution execution);
    }

    public interface IArtifactRepository
    {
        Task AddAsync(Artifact artifact);

        Task<IReadOnlyList<Artifact>> GetByExecutionIdAsync(Guid executionId);
    }

    public interface IStepRepository
    {
        Task AddAsync(Step step);
    }

    /// <summary>
    /// Agrupa os repositórios usados pelo motor de workflow e permite salvar tudo de uma vez.
    /// </summary>
    public interface IExecutionContext
    {
        IAgentRepository Agents { get; }

        IExecutionRepository Executions { get; }

        IArtifactRepository Artifacts { get; }

        IStepRepository Steps { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

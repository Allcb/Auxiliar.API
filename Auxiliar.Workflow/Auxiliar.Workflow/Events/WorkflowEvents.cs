using Auxiliar.Infra.CrossCutting.Bus.EventBus;

namespace Auxiliar.Workflow.Events
{
    public abstract record WorkflowEvent : IEvent
    {
        public DateTime OccurredAt { get; } = DateTime.Now;
    }

    public record ExecutionStartedEvent(Guid ExecutionId) : WorkflowEvent;

    public record AgentStepCompletedEvent(Guid ExecutionId, Guid AgentId, Guid ArtifactId) : WorkflowEvent;

    public record ExecutionCompletedEvent(Guid ExecutionId) : WorkflowEvent;

    public record ExecutionFailedEvent(Guid ExecutionId, string ErrorMessage) : WorkflowEvent;
}

using Auxiliar.Domain.Core.Enum;

namespace Auxiliar.Domain.Core.Models
{
    public class Step : Entity
    {
        #region Construtores Protegidos

        // Construtor exigido pelo Entity Framework
        protected Step()
        {
        }

        #endregion Construtores Protegidos

        #region Construtores Publicos

        public Step(Guid executionId, Guid agentId, Guid? artifactId, StepStatusEnum status)
        {
            ExecutionId = executionId;
            AgentId = agentId;
            ArtifactId = artifactId;
            Status = status;
            CompletedAt = status == StepStatusEnum.Completed ? DateTime.Now : null;
            Ativo = true;
        }

        #endregion Construtores Publicos

        #region Propriedades Publicas

        public Guid ExecutionId { get; private set; }
        public Guid AgentId { get; private set; }
        public Guid? ArtifactId { get; private set; }
        public StepStatusEnum Status { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        // Relacionamentos
        public Execution Execution { get; private set; }

        public Agent Agent { get; private set; }

        public Artifact Artifact { get; private set; }

        #endregion Propriedades Publicas
    }
}

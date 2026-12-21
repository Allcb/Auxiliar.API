using Auxiliar.Domain.Core.Enum;

namespace Auxiliar.Domain.Core.Models
{
    public class Artifact : Entity
    {
        #region Construtores Protegidos

        // Construtor exigido pelo Entity Framework
        protected Artifact()
        {
        }

        #endregion Construtores Protegidos

        #region Construtores Publicos

        public Artifact(Guid executionId,
                        Guid agentId,
                        ArtifactTypeEnum type,
                        string content,
                        string fileName,
                        string contentType)
        {
            ExecutionId = executionId;
            AgentId = agentId;
            Type = type;
            Content = content;
            FileName = fileName;
            ContentType = contentType;
            Ativo = true;
        }

        #endregion Construtores Publicos

        #region Propriedades Publicas

        public Guid ExecutionId { get; private set; }
        public Guid AgentId { get; private set; }
        public ArtifactTypeEnum Type { get; private set; }
        public string Content { get; private set; }
        public string FileName { get; private set; }
        public string ContentType { get; private set; }

        // Relacionamentos
        public Execution Execution { get; private set; }

        public Agent Agent { get; private set; }

        #endregion Propriedades Publicas
    }
}

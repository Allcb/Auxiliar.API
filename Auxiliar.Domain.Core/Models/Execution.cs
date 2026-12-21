using Auxiliar.Domain.Core.Enum;

namespace Auxiliar.Domain.Core.Models
{
    public class Execution : Entity
    {
        #region Construtores Protegidos

        // Construtor exigido pelo Entity Framework
        protected Execution()
        {
        }

        #endregion Construtores Protegidos

        #region Construtores Publicos

        public Execution(Guid userId, string inputCommand)
        {
            UserId = userId;
            InputCommand = inputCommand;
            Status = ExecutionStatusEnum.Created;
            StartedAt = DateTime.Now;
            Ativo = true;
        }

        #endregion Construtores Publicos

        #region Propriedades Publicas

        public Guid UserId { get; private set; }
        public string InputCommand { get; private set; }
        public ExecutionStatusEnum Status { get; private set; }
        public DateTime StartedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public TimeSpan? Duration { get; private set; }
        public string ErrorMessage { get; private set; }

        // Relacionamentos
        public ICollection<Step> Steps { get; private set; } = new List<Step>();

        public ICollection<Artifact> Artifacts { get; private set; } = new List<Artifact>();

        #endregion Propriedades Publicas

        #region Metodos Publicos

        public void MarkAsRunning()
        {
            Status = ExecutionStatusEnum.Running;
            DataModificacao = DateTime.Now;
        }

        public void Complete()
        {
            Finish(ExecutionStatusEnum.Completed);
        }

        public void Fail(string errorMessage)
        {
            ErrorMessage = errorMessage;
            Finish(ExecutionStatusEnum.Failed);
        }

        #endregion Metodos Publicos

        #region Metodos Privados

        private void Finish(ExecutionStatusEnum status)
        {
            Status = status;
            CompletedAt = DateTime.Now;
            Duration = CompletedAt - StartedAt;
            DataModificacao = CompletedAt;
        }

        #endregion Metodos Privados
    }
}

namespace Auxiliar.Domain.Core.Models
{
    public class Agent : Entity
    {
        #region Construtores Protegidos

        // Construtor exigido pelo Entity Framework
        protected Agent()
        {
        }

        #endregion Construtores Protegidos

        #region Construtores Publicos

        public Agent(string name, string role, string systemPrompt, int order)
        {
            Name = name;
            Role = role;
            SystemPrompt = systemPrompt;
            Order = order;
            Ativo = true;
        }

        #endregion Construtores Publicos

        #region Propriedades Publicas

        public string Name { get; private set; }
        public string Role { get; private set; }
        public string SystemPrompt { get; private set; }
        public int Order { get; private set; }

        // Relacionamentos
        public ICollection<Step> Steps { get; private set; } = new List<Step>();

        public ICollection<Artifact> Artifacts { get; private set; } = new List<Artifact>();

        #endregion Propriedades Publicas

        #region Metodos Publicos

        public void UpdateSystemPrompt(string systemPrompt)
        {
            if (string.IsNullOrWhiteSpace(systemPrompt))
                throw new ArgumentException("O prompt do agente não pode ser vazio.", nameof(systemPrompt));

            SystemPrompt = systemPrompt;
            DataModificacao = DateTime.Now;
        }

        #endregion Metodos Publicos
    }
}

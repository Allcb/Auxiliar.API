using System.Text;

namespace Auxiliar.Infra.CrossCutting.LLM.Models
{
    /// <summary>
    /// Contexto enviado para a LLM: o pedido original do usuário e o que os agentes anteriores já produziram.
    /// </summary>
    public class AgentContext
    {
        public Guid ExecutionId { get; init; }
        public string InputCommand { get; init; }
        public IReadOnlyList<PreviousArtifact> PreviousArtifacts { get; init; } = Array.Empty<PreviousArtifact>();

        public string ToPromptString()
        {
            StringBuilder _prompt = new();

            _prompt.AppendLine("## Pedido do usuário");
            _prompt.AppendLine(InputCommand);

            foreach (PreviousArtifact artifact in PreviousArtifacts)
            {
                _prompt.AppendLine();
                _prompt.AppendLine($"## Resultado do agente {artifact.AgentName} ({artifact.FileName})");
                _prompt.AppendLine(artifact.Content);
            }

            return _prompt.ToString();
        }
    }

    public record PreviousArtifact(string AgentName, string FileName, string Content);
}

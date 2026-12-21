namespace Auxiliar.Infra.CrossCutting.LLM.Models
{
    public class LLMResponse
    {
        public string Content { get; init; }
        public int TokensUsed { get; init; }
        public string Model { get; init; }
    }

    // Formato da resposta de /chat/completions (padrão OpenAI, usado também pelo GitHub Models e Azure OpenAI)
    public class OpenAIResponse
    {
        public string model { get; set; }
        public List<OpenAIChoice> choices { get; set; } = new();
        public OpenAIUsage usage { get; set; }
    }

    public class OpenAIChoice
    {
        public OpenAIMessage message { get; set; }
    }

    public class OpenAIMessage
    {
        public string role { get; set; }
        public string content { get; set; }
    }

    public class OpenAIUsage
    {
        public int total_tokens { get; set; }
    }
}

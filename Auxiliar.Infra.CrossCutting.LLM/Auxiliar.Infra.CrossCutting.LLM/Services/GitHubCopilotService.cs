using Auxiliar.Infra.CrossCutting.LLM.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Auxiliar.Infra.CrossCutting.LLM.Services
{
    /// <summary>
    /// Chama um endpoint compatível com OpenAI (/chat/completions).
    /// Configuração em appsettings: GitHub:BaseUrl, GitHub:Model e GitHub:ApiKey.
    /// </summary>
    public class GitHubCopilotService : ILLMService
    {
        public const string HttpClientName = "GitHubCopilot";

        private readonly HttpClient _httpClient;
        private readonly string _model;

        public GitHubCopilotService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient(HttpClientName);
            _model = configuration["GitHub:Model"];

            string _apiKey = configuration["GitHub:ApiKey"];

            if (!string.IsNullOrWhiteSpace(_apiKey))
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<LLMResponse> GenerateAsync(string systemPrompt, AgentContext context, CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = context.ToPromptString() }
                },
                temperature = 0.7,
                max_tokens = 4000,
                stream = false
            };

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("chat/completions", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            OpenAIResponse result = await response.Content.ReadFromJsonAsync<OpenAIResponse>(cancellationToken: cancellationToken);

            if (result?.choices is null || result.choices.Count == 0)
                throw new InvalidOperationException("A LLM não retornou nenhuma resposta.");

            return new LLMResponse
            {
                Content = result.choices[0].message?.content,
                TokensUsed = result.usage?.total_tokens ?? 0,
                Model = result.model ?? _model
            };
        }
    }
}

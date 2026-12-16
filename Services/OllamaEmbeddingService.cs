using renjibackend.Interfaces;
using System.Net.Http.Json;
using System.Text.Json.Serialization;


namespace renjibackend.Services
{
    public class OllamaEmbeddingService : IEmbeddingService
    {

        private class OllamaEmbeddingResponse
        {
            [JsonPropertyName("embeddings")]
            public List<List<float>> Embeddings { get; set; } = new();
        }

        private readonly HttpClient _httpClient;
        private readonly string _model;

        public OllamaEmbeddingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            var baseUrl = configuration["Ollama:BaseUrl"]
                ?? throw new InvalidOperationException("Ollama base URL is not configured.");

            _httpClient.BaseAddress ??= new Uri(baseUrl);

            _model = configuration["Ollama:EmbeddingModel"]
                ?? throw new InvalidOperationException(
                    "Ollama embedding model is not configured.");
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Text cannot be empty.", nameof(text));
            }

            var request = new
            {
                model = _model,
                input = text
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/embed",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken: cancellationToken);

            if (result == null || result.Embeddings.Count == 0)
            {
                throw new InvalidOperationException( "Ollama returned no embeddings.");
            }

            return result.Embeddings[0].ToArray();
        }


    }
}

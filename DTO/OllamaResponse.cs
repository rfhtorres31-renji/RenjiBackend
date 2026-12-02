using System;
using System.Text.Json.Serialization;

namespace renjibackend.DTO
{
    public class OllamaResponse
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("message")]
        public MessageDto Message { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }

        [JsonPropertyName("done_reason")]
        public string DoneReason { get; set; }

        [JsonPropertyName("total_duration")]
        public long TotalDuration { get; set; }

        [JsonPropertyName("load_duration")]
        public long LoadDuration { get; set; }

        [JsonPropertyName("prompt_eval_count")]
        public int PromptEvalCount { get; set; }

        [JsonPropertyName("prompt_eval_cached_count")]
        public int PromptEvalCachedCount { get; set; }

        [JsonPropertyName("prompt_eval_duration")]
        public long PromptEvalDuration { get; set; }

        [JsonPropertyName("eval_count")]
        public int EvalCount { get; set; }

        [JsonPropertyName("eval_duration")]
        public long EvalDuration { get; set; }
    }

    public class MessageDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    public class IncidentReportContent
    {
        [JsonPropertyName("severity")]
        public string Severity { get; set; }

        [JsonPropertyName("hazards")]
        public List<string> Hazards { get; set; }

        [JsonPropertyName("resources_needed")]
        public List<string> ResourcesNeeded { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; }
    }

}

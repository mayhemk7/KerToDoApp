using System.Text.Json.Serialization;

namespace KerToDoApp.Web.Models;

public class LlmResponse
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("response")]
    public string Response { get; set; } = "";

    [JsonPropertyName("total_duration")]
    public long TotalDuration { get; set; }

    [JsonPropertyName("eval_count")]
    public int TokenCount { get; set; }

    [JsonPropertyName("eval_duration")]
    public long EvaluationDuration { get; set; }

    public double ResponseTimeSeconds =>
        TotalDuration / 1_000_000_000.0;

    public double TokensPerSecond =>
        EvaluationDuration > 0
            ? TokenCount / (EvaluationDuration / 1_000_000_000.0)
            : 0;
}

public class OllamaModelList
{
    public List<OllamaModel> Models { get; set; } = new();
}

public class OllamaModel
{
    public string Name { get; set; } = "";
}
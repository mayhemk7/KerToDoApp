using System.Net.Http.Json;
using KerToDoApp.Web.Models;

namespace KerToDoApp.Web.Services;

public class OllamaService
{
    private readonly HttpClient _httpClient;

    public OllamaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<string>> GetModelsAsync()
    {
        var result = await _httpClient
            .GetFromJsonAsync<OllamaModelList>("api/tags");

        return result?.Models
            .Select(model => model.Name)
            .ToList() ?? new List<string>();
    }

    public async Task<LlmResponse> GenerateAsync(
        string model,
        string prompt,
        string systemPrompt,
        double temperature,
        int maxTokens)
    {
        var request = new
        {
            model,
            prompt,
            system = systemPrompt,
            stream = false,

            options = new
            {
                temperature,
                num_predict = maxTokens
            }
        };

        using var response = await _httpClient
            .PostAsJsonAsync("api/generate", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new Exception(error);
        }

        return await response.Content
            .ReadFromJsonAsync<LlmResponse>()
            ?? throw new Exception("No response received.");
    }
}
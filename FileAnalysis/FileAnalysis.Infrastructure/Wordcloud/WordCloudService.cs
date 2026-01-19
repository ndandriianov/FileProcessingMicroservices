using System.Text;
using System.Text.Json;
using FileAnalysis.UseCases;
using FileAnalysis.UseCases.InfrastructureInterfaces;

namespace FileAnalysis.Infrastructure.Wordcloud;

internal sealed class WordCloudService(IHttpClientFactory httpClientFactory) : IWordCloudService
{
    public async Task<byte[]> GenerateWordCloudAsync(string fileContent)
    {
        try
        {
            var client = httpClientFactory.CreateClient();
            var payload = new
            {
                text = fileContent,
                width = 800,
                height = 400,
                format = "png"
            };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://quickchart.io/wordcloud", content);
            if (!response.IsSuccessStatusCode) return [];

            var result = await response.Content.ReadAsByteArrayAsync();
            return result;
        }
        catch
        {
            return [];
        }
    }
}
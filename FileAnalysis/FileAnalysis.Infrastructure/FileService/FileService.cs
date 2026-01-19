using System.Net.Http.Json;
using DTOs;
using FileAnalysis.UseCases.InfrastructureInterfaces;

namespace FileAnalysis.Infrastructure.FileService;

public class FileService(IHttpClientFactory httpClientFactory) : IFileService
{
    public async Task<FileDto?> GetFileAsync(int id)
    {
        try
        {
            var client = httpClientFactory.CreateClient("FileService");
            var response = await client.GetAsync($"api/files/{id}", HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FileDto>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[GetFileAsync] Ошибка запроса: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GetFileAsync] Ошибка: {ex.Message}");
            return null;
        }
    }
}
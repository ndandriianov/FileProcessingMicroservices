using System.Net;
using System.Net.Http.Headers;
using System.Text;
using DTOs;

namespace ApiGateway.Endpoints;

public static class StoringEndpoints
{
    public static WebApplication MapStoringEndpoints(this WebApplication app, IHttpClientFactory httpClientFactory)
    {
        app.MapPost("/api/upload-file", async (IFormFile file) =>
        {
            if (file is null || file.Length == 0)
                return Results.BadRequest("Файл не был передан");

            try
            {
                await using var stream = file.OpenReadStream();
                using var content = new MultipartFormDataContent();
                content.Add(new StreamContent(stream)
                {
                    Headers =
                    {
                        ContentType = new MediaTypeHeaderValue(file.ContentType)
                    }
                }, "uploadedFile", file.FileName);

                var client = httpClientFactory.CreateClient("FileService");
                var response = await client.PostAsync("/api/upload-file", content);
                var responseString = await response.Content.ReadAsStringAsync();

                return Results.Content(
                    responseString,
                    response.Content.Headers.ContentType?.ToString() ?? "application/json",
                    null,
                    (int)response.StatusCode
                );
            }
            catch (HttpRequestException)
            {
                return Results.Problem("Сервис хранения файлов недоступен", statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            catch (TimeoutException)
            {
                return Results.Problem("Время ожидания сервиса истекло", statusCode: StatusCodes.Status504GatewayTimeout);
            }
            catch (Exception)
            {
                return Results.Problem("Произошла внутренняя ошибка", statusCode: StatusCodes.Status500InternalServerError);
            }
        })
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status503ServiceUnavailable)
        .Produces(StatusCodes.Status504GatewayTimeout)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithName("UploadFile")
        .WithSummary("Метод для загрузки текстовых файлов")
        .WithDescription("Метод для загрузки текстовых файлов. Если уже есть полностью идентичный, то возвращает его id. " +
                         "Иначе создает новую запись и возвращает новое id")
        .WithOpenApi();

        app.MapGet("api/files/{id:int}", async (int id) =>
        {
            try
            {
                var client = httpClientFactory.CreateClient("FileService");
                var response = await client.GetAsync($"api/files/{id}", HttpCompletionOption.ResponseHeadersRead);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return Results.NotFound($"Файл с ID {id} не найден");

                if (!response.IsSuccessStatusCode)
                    return Results.StatusCode((int)response.StatusCode);

                var file = await response.Content.ReadFromJsonAsync<FileDto>();
                if (file == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                var fileBytes = Encoding.UTF8.GetBytes(file.Content);

                return Results.File(
                    fileBytes,
                    "text/plain",
                    file.Name
                );
            }
            catch (HttpRequestException)
            {
                return Results.Problem("Сервис хранения файлов недоступен", statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            catch (TimeoutException)
            {
                return Results.Problem("Время ожидания сервиса истекло", statusCode: StatusCodes.Status504GatewayTimeout);
            }
            catch (Exception)
            {
                return Results.Problem("Произошла внутренняя ошибка", statusCode: StatusCodes.Status500InternalServerError);
            }
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status503ServiceUnavailable)
        .Produces(StatusCodes.Status504GatewayTimeout)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithName("get-file")
        .WithSummary("Возвращает файл по id")
        .WithOpenApi();

        return app;
    }
}

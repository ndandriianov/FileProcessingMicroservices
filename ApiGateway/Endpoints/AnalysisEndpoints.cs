using System.Net;
using DTOs;

namespace ApiGateway.Endpoints;

public static class AnalysisEndpoints
{
    public static WebApplication MapAnalysisEndpoints(this WebApplication app, IHttpClientFactory httpClientFactory)
    {
        app.MapGet("api/analysis/{id:int}", async (int id) =>
        {
            try
            {
                var client = httpClientFactory.CreateClient("AnalysisService");
                var response = await client.GetAsync($"api/analysis/{id}");

                if (!response.IsSuccessStatusCode)
                    return Results.StatusCode((int)response.StatusCode);

                var json = await response.Content.ReadFromJsonAsync<ResultDto>();
                return json == null ? Results.StatusCode(StatusCodes.Status500InternalServerError) : Results.Ok(json);
            }
            catch (HttpRequestException)
            {
                return Results.Problem("Сервис анализа недоступен", statusCode: StatusCodes.Status503ServiceUnavailable);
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
        .Produces<ResultDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .Produces(StatusCodes.Status503ServiceUnavailable)
        .Produces(StatusCodes.Status504GatewayTimeout)
        .WithName("get-analysis")
        .WithSummary("Проводит анализ для файла с таким id")
        .WithDescription("Проводит анализ для файла с таким id. Если анализ для этого файла уже проводился, то возвращает" +
                         " данные из базы")
        .WithOpenApi();

        app.MapGet("api/analysis/cloud/{id:int}", async (int id) =>
        {
            try
            {
                var client = httpClientFactory.CreateClient("AnalysisService");
                var response = await client.GetAsync($"api/analysis/cloud/{id}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return Results.NotFound();

                if (!response.IsSuccessStatusCode)
                    return Results.StatusCode((int)response.StatusCode);

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                return Results.File(imageBytes, "image/png");
            }
            catch (HttpRequestException)
            {
                return Results.Problem("Сервис анализа недоступен", statusCode: StatusCodes.Status503ServiceUnavailable);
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
        .Produces(StatusCodes.Status500InternalServerError)
        .Produces(StatusCodes.Status503ServiceUnavailable)
        .Produces(StatusCodes.Status504GatewayTimeout)
        .WithName("get-cloud")
        .WithSummary("Возвращает облако слов, соответсвующее файлу с данным id")
        .WithDescription("Возвращает облако слов, соответсвующее файлу с данным id. Если для него еще не проводился анализ, " +
                         "то вернет 404")
        .WithOpenApi();

        return app;
    }
}

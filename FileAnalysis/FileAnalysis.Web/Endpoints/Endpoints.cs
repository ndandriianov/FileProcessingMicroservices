using FileAnalysis.UseCases;

namespace FileAnalysis.Web.Endpoints;

public static class Endpoints
{
    public static WebApplication MapEndpoints(this WebApplication app, IHttpClientFactory httpClientFactory)
    {
        app.MapGet("/api/analysis/{id:int}", async (int id, IFileAnalysisService fileAnalysisService) =>
        {
            try
            {
                var results = await fileAnalysisService.AnalyzeFileAsync(id);
                return Results.Ok(results);
            }
            catch (FileNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithName("get-file-analysis");
        
        app.MapGet("/api/analysis/cloud/{id:int}", (int id, IFileAnalysisService fileAnalysisService) =>
        {
            var results = fileAnalysisService.GetCloud(id);
            return Task.FromResult(results.Length == 0 ? Results.NotFound() : Results.File(results, "image/png"));
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithName("get-cloud");
        
        return app;
    }
}
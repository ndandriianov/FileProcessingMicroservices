using System.Text;
using DTOs;
using FileStoring.UseCases;

namespace FileStoring.Web.Endpoints;

public static class Endpoints
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        app.MapPost("/api/upload-file", async (IFormFile uploadedFile, IFileStoringService fileStoringService) =>
        {
            if (uploadedFile.Length == 0)
                return Results.BadRequest("Файл пустой");

            if (Path.GetExtension(uploadedFile.FileName) != ".txt")
                return Results.BadRequest("Разрешены только .txt файлы");
            
            using var streamReader = new StreamReader(uploadedFile.OpenReadStream());
            var content = await streamReader.ReadToEndAsync();
            var file = new FileDto(uploadedFile.FileName, content);
            var id = fileStoringService.AddFile(file);
            
            return Results.Ok(id);
        })
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status200OK)
        .WithName("upload-file")
        .WithOpenApi();
        
        
        app.MapGet("/api/files/{id:int}", (int id, IFileStoringService fileStoringService) => 
        {
            try
            {
                return Results.Ok(fileStoringService.GetFile(id));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound($"Файл с ID {id} не найден");
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
            
                /*
                var file = fileStoringService.GetFile(id);
                var fileBytes = Encoding.UTF8.GetBytes(file.Content);

                return Results.File(
                    fileBytes,
                    "text/plain",
                    file.Name
                );
                */
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithName("get-file")
        .WithOpenApi();

        
        return app;
    }
}
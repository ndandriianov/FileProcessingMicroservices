using FileAnalysis.Infrastructure;
using FileAnalysis.UseCases;
using FileAnalysis.Web.Endpoints;
using FileStorage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddUseCases();
builder.Services.AddInfrastructure();
builder.Services.AddCommon();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("FileService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["FILE_SERVICE_URL"]);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapEndpoints(app.Services.GetRequiredService<IHttpClientFactory>());

app.Run();
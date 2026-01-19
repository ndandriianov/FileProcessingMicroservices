using ApiGateway.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();
builder.Services.AddHttpClient("FileService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["FILE_SERVICE_URL"]);
});
builder.Services.AddHttpClient("AnalysisService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ANALYZE_SERVICE_URL"]);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapStoringEndpoints(app.Services.GetRequiredService<IHttpClientFactory>());
app.MapAnalysisEndpoints(app.Services.GetRequiredService<IHttpClientFactory>());

app.Run();
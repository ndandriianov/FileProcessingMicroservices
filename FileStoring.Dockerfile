FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["FileStoring/FileStoring.Infrastructure/FileStoring.Infrastructure.csproj", "FileStoring/FileStoring.Infrastructure/"]
COPY ["FileStoring/FileStoring.UseCases/FileStoring.UseCases.csproj", "FileStoring/FileStoring.UseCases/"]
COPY ["FileStoring/FileStoring.Web/FileStoring.Web.csproj", "FileStoring/FileStoring.Web/"]
COPY ["Common/DTOs/DTOs.csproj", "Common/DTOs/"]
COPY ["Common/FileStorage/FileStorage.csproj", "Common/FileStorage/"]
COPY ["Common/Helpers/Helpers.csproj", "Common/Helpers/"]

RUN dotnet restore "FileStoring/FileStoring.Web/FileStoring.Web.csproj"
COPY . .

WORKDIR "/src/FileStoring/FileStoring.Web"

RUN dotnet publish -c Release -o /out
RUN ls /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileStoring.Web.dll"]

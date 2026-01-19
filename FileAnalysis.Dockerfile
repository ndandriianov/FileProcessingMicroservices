FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["FileAnalysis/FileAnalysis.UseCases/FileAnalysis.UseCases.csproj", "FileAnalysis/FileAnalysis.UseCases/"]
COPY ["FileAnalysis/FileAnalysis.Web/FileAnalysis.Web.csproj", "FileAnalysis/FileAnalysis.Web/"]
COPY ["Common/DTOs/DTOs.csproj", "Common/DTOs/"]
COPY ["Common/FileStorage/FileStorage.csproj", "Common/FileStorage/"]
COPY ["Common/Helpers/Helpers.csproj", "Common/Helpers/"]


RUN dotnet restore "FileAnalysis/FileAnalysis.Web/FileAnalysis.Web.csproj"
COPY . .

WORKDIR "/src/FileAnalysis/FileAnalysis.Web"

RUN dotnet publish -c Release -o /out
RUN ls /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileAnalysis.Web.dll"]

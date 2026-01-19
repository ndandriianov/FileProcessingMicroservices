FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ApiGateway/ApiGateway.csproj", "ApiGateway/"]
COPY ["Common/DTOs/DTOs.csproj", "Common/DTOs/"]


RUN dotnet restore "ApiGateway/ApiGateway.csproj"
COPY . .

WORKDIR "/src/ApiGateway"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "ApiGateway.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Compartilhaai.Api/Compartilhaai.Api.csproj", "src/Compartilhaai.Api/"]
RUN dotnet restore "src/Compartilhaai.Api/Compartilhaai.Api.csproj"
COPY . .
WORKDIR "/src/src/Compartilhaai.Api"
RUN dotnet build "Compartilhaai.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Compartilhaai.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Compartilhaai.Api.dll"]
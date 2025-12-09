FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["projCSharp.Api/projCSharp.Api.csproj", "projCSharp.Api/"]
COPY ["projCSharp.Application/projCSharp.Application.csproj", "projCSharp.Application/"]
COPY ["projCSharp.Domain/projCSharp.Domain.csproj", "projCSharp.Domain/"]
COPY ["projCSharp.Infrastructure/projCSharp.Infrastructure.csproj", "projCSharp.Infrastructure/"]
RUN dotnet restore "projCSharp.Api/projCSharp.Api.csproj"
COPY . .
WORKDIR "/src/projCSharp.Api"
RUN dotnet build "./projCSharp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./projCSharp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "projCSharp.Api.dll"]

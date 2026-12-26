FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5213

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN apt-get update \
    && apt-get install -y --no-install-recommends python3 python-is-python3
RUN dotnet workload install wasm-tools
COPY ["src/Client/Client.csproj", "./Client/"]
COPY ["src/Core/Core.csproj", "./Core/"]
COPY ["src/Client.Worker/Client.Worker.csproj", "./Client.Worker/"]
RUN dotnet restore "./Client/Client.csproj"
COPY ./src/. .
WORKDIR "/src/Client"
RUN dotnet build "./Client.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
ARG APP_VERSION=1.0.0
RUN dotnet publish "./Client.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false /p:Version=$APP_VERSION

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Client.dll"]

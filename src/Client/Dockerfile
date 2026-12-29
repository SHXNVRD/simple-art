FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG APP_VERSION=1.0.0
WORKDIR /src
RUN apt-get update \
    && apt-get install -y --no-install-recommends python3 python-is-python3
RUN dotnet workload install wasm-tools
COPY ["Directory.Build.props", "./"]
COPY ["src/Client/Client.csproj", "./Client/"]
COPY ["src/Core/Core.csproj", "./Core/"]
COPY ["src/Client.Worker/Client.Worker.csproj", "./Client.Worker/"]
RUN dotnet restore "./Client/Client.csproj"
COPY ./src .
WORKDIR "/src/Client"
RUN dotnet publish "./Client.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false /p:Version=$APP_VERSION

FROM nginx:stable-alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY ["src/Client/nginx.conf", "/etc/nginx/conf.d/default.conf"]
EXPOSE 80

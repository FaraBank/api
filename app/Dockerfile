# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

USER root
WORKDIR /app

EXPOSE 8080
EXPOSE 8081

# Install runtime dependencies once
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ca-certificates \
    && rm -rf /var/lib/apt/lists/*

COPY assets/tls/root-ca.pem /usr/local/share/ca-certificates/root-ca.crt
RUN chmod 644 /usr/local/share/ca-certificates/root-ca.crt \
    && update-ca-certificates --fresh

USER app

# ==============================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_MODE=CI
ARG BUILD_CONFIGURATION=Release

ENV CI=true
ENV HUSKY=0

WORKDIR /src

# Copy only restore inputs
COPY Directory.Packages.props .
COPY app/app.csproj app/

# Restore
RUN --mount=type=cache,target=/root/.nuget/packages \
    --mount=type=bind,source=.nuget,target=/nuget \
    if [ "$BUILD_MODE" = "local" ]; then \
        dotnet nuget add source /nuget --name LocalSource && \
        dotnet restore app/app.csproj && \
        dotnet nuget remove source LocalSource; \
    else \
        dotnet restore app/app.csproj; \
    fi

# Copy remaining source
COPY .editorconfig .
COPY app/ app/

# Publish (no separate build)
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish app/app.csproj \
        -c $BUILD_CONFIGURATION \
        -o /publish \
        --no-restore \
        /p:UseAppHost=false

# ==============================================

FROM base AS final

COPY --from=build /publish .

ENTRYPOINT ["dotnet", "No1.FaraBank.Api.dll"]
# syntax=docker/dockerfile:1.7

ARG DN_VER

# ==========================================================
# Runtime image
# ==========================================================

FROM mcr.microsoft.com/dotnet/aspnet:${DN_VER} AS base

USER root
WORKDIR /app

EXPOSE 8080
EXPOSE 8081

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ca-certificates \
    && rm -rf /var/lib/apt/lists/*

COPY assets/tls/root-ca.pem /usr/local/share/ca-certificates/root-ca.crt

RUN chmod 644 /usr/local/share/ca-certificates/root-ca.crt \
    && update-ca-certificates --fresh

USER app

# ==========================================================
# Local NuGet packages: empty unless overridden with
# `--build-context n2x=<directory>`
# ==========================================================

FROM scratch AS n2x

# ==========================================================
# Build image
# ==========================================================

FROM mcr.microsoft.com/dotnet/sdk:${DN_VER} AS build

ARG BUILD_MODE=CI
ARG BUILD_CONFIGURATION=Release

ENV CI=true
ENV HUSKY=0

WORKDIR /src

# Copy only files required for restore
COPY Directory.Packages.props ./
COPY app/app.csproj app/

# Restore dependencies (cached)
RUN --mount=type=cache,target=/root/.nuget/packages \
    --mount=type=bind,from=n2x,target=/nuget \
    if [ "$BUILD_MODE" = "local" ]; then \
        dotnet nuget add source /nuget --name LocalSource && \
        dotnet restore app/app.csproj && \
        dotnet nuget remove source LocalSource; \
    else \
        dotnet restore app/app.csproj; \
    fi

# Copy application source
COPY .editorconfig ./
COPY app/ app/

# Publish (build included)
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish app/app.csproj \
        -c $BUILD_CONFIGURATION \
        -o /publish \
        /p:UseAppHost=false

# ==========================================================
# Final image
# ==========================================================

FROM base AS final

COPY --from=build /publish .

ENTRYPOINT ["dotnet", "No1.FaraBank.Api.dll"]
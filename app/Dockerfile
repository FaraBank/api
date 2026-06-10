# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
RUN apt-get update && apt-get install -y tree
ARG BUILD_CONFIGURATION=Debug
ARG BUILD_INSTANT=unknown
ARG BUILD_HASH=unknown
# Skip git-hook tooling during image build (see app.csproj InstallHusky target).
ENV CI=true
ENV HUSKY=0
WORKDIR /src
RUN echo "Building $BUILD_HASH at: $BUILD_INSTANT"

RUN pwd
COPY ./msb ./msb
WORKDIR /src/app
COPY app/app.csproj .
COPY Directory.Packages.props .
RUN --mount=type=bind,source=.nuget,target=/nuget \
    dotnet nuget add source /nuget --name LocalSource && \
    dotnet restore "app.csproj" && \
    dotnet nuget remove source LocalSource
COPY ./app .
COPY ./.editorconfig .
RUN tree -a -L 9 /src
RUN dotnet build "./app.csproj" -o /build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Debug
RUN dotnet publish "./app.csproj" -c $BUILD_CONFIGURATION -o /publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app

COPY --from=publish /publish .
RUN ls -ahlt
ENTRYPOINT ["dotnet", "No1.FaraBank.Api.dll"]
# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Debug
ARG BUILD_TIMESTAMP=unknown
WORKDIR /src
RUN echo "Building at: $BUILD_TIMESTAMP"

COPY ["app/Farabank.csproj", ""]
RUN --mount=type=bind,source=.nuget,target=/nuget \
    dotnet nuget add source /nuget --name LocalSource && \
    dotnet restore "./Farabank.csproj" && \
    dotnet nuget remove source LocalSource
COPY ./app/cs .
COPY ./app/appsettings.Development.json .
COPY ./app/appsettings.json .
COPY ./app/hash.sh .
RUN ls -ahlt
RUN ./hash.sh . --exclude obj hash.sh
WORKDIR "/src"
RUN dotnet build "./Farabank.csproj" -o /build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Debug
RUN dotnet publish "./Farabank.csproj" -c $BUILD_CONFIGURATION -o /publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /publish .
RUN sha256sum Farabank.dll
ENTRYPOINT ["dotnet", "Farabank.dll"]
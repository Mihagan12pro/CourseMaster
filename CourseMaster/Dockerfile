# Base stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files
COPY ["CourseMaster/CourseMaster.csproj", "CourseMaster/"]
COPY ["CourseMaster.Model/CourseMaster.Model.csproj", "CourseMaster.Model/"]
COPY ["CourseMaster.Infrastructure.Database/CourseMaster.Infrastructure.Database.csproj","CourseMaster.Infrastructure.Database/"]

# Restore dependencies
RUN dotnet restore "CourseMaster/CourseMaster.csproj"

# Copy source code
COPY . .

# Build application
WORKDIR /src/CourseMaster
RUN dotnet build "CourseMaster.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "CourseMaster.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CourseMaster.dll"]

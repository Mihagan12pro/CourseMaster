FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CourseMaster/CourseMaster.csproj", "CourseMaster/"]
COPY ["CourseMaster.Domain/CourseMaster.Domain.csproj", "CourseMaster.Domain/"]
COPY ["CourseMaster.Infrastructure.Database/CourseMaster.Infrastructure.Database.csproj", "CourseMaster.Infrastructure.Database/"]
RUN dotnet restore "CourseMaster/CourseMaster.csproj"
COPY . .
WORKDIR "/src/CourseMaster"
RUN dotnet build "./CourseMaster.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CourseMaster.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CourseMaster.dll"]

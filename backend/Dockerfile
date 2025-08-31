FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PackageIssueTracker.API/PackageIssueTracker.API.csproj", "PackageIssueTracker.API/"]
RUN dotnet restore "PackageIssueTracker.API/PackageIssueTracker.API.csproj"
COPY . .
WORKDIR "/src/PackageIssueTracker.API"
RUN dotnet build "PackageIssueTracker.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PackageIssueTracker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PackageIssueTracker.API.dll"]

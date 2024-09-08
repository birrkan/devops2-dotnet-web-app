# Base image with the .NET runtime
#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS base
WORKDIR /app
EXPOSE 5000

# Installing dotnet-ef tool
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

# Building image with SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DotNet-WebApp.csproj", "./"]
RUN dotnet restore "./DotNet-WebApp.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "DotNet-WebApp.csproj" -c Release -o /app/build

# Publishing the app
FROM build AS publish
RUN dotnet publish "DotNet-WebApp.csproj" -c Release -o /app/publish

# Final image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ef", "database", "update", "--no-build"]
CMD ["dotnet", "DotNet-WebApp.dll"]

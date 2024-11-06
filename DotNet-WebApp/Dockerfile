# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["DotNet-WebApp.csproj", "./"]
RUN dotnet restore "./DotNet-WebApp.csproj"
COPY . .
RUN dotnet publish "DotNet-WebApp.csproj" -c Release -o /app/publish

# Use the ASP.NET runtime image for the final app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish .

RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

EXPOSE 80
ENTRYPOINT ["dotnet", "DotNet-WebApp.dll"]

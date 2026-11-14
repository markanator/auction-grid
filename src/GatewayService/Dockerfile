FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# restore as a cached layer: only project files
COPY src/GatewayService/GatewayService.csproj src/GatewayService/
RUN dotnet restore src/GatewayService/GatewayService.csproj

# copy sources and publish
COPY src/GatewayService src/GatewayService
# appsettings.json is gitignored; build it from the tracked example
RUN cp src/GatewayService/appsettings.example.json src/GatewayService/appsettings.json
RUN dotnet publish src/GatewayService/GatewayService.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
COPY --from=build /out .
ENTRYPOINT ["dotnet", "GatewayService.dll"]

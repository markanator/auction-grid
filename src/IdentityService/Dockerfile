FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# restore as a cached layer: only project files
COPY src/IdentityService/IdentityService.csproj src/IdentityService/
RUN dotnet restore src/IdentityService/IdentityService.csproj

# copy sources and publish
COPY src/IdentityService src/IdentityService
# appsettings.json is gitignored; build it from the tracked example
RUN cp src/IdentityService/appsettings.example.json src/IdentityService/appsettings.json
RUN dotnet publish src/IdentityService/IdentityService.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
COPY --from=build /out .
ENTRYPOINT ["dotnet", "IdentityService.dll"]

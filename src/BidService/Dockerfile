FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# restore as a cached layer: only project files
COPY src/BidService/BidService.csproj src/BidService/
COPY src/Contracts/Contracts.csproj src/Contracts/
RUN dotnet restore src/BidService/BidService.csproj

# copy sources and publish
COPY src/BidService src/BidService
COPY src/Contracts src/Contracts
# appsettings.json is gitignored; build it from the tracked example
RUN cp src/BidService/appsettings.example.json src/BidService/appsettings.json
RUN dotnet publish src/BidService/BidService.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
COPY --from=build /out .
ENTRYPOINT ["dotnet", "BidService.dll"]

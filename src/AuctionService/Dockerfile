FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# restore as a cached layer: only project files
COPY src/AuctionService/AuctionService.csproj src/AuctionService/
COPY src/Contracts/Contracts.csproj src/Contracts/
RUN dotnet restore src/AuctionService/AuctionService.csproj

# copy sources and publish
COPY src/AuctionService src/AuctionService
COPY src/Contracts src/Contracts
# appsettings.json is gitignored; build it from the tracked example
RUN cp src/AuctionService/appsettings.example.json src/AuctionService/appsettings.json
RUN dotnet publish src/AuctionService/AuctionService.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
COPY --from=build /out .
ENTRYPOINT ["dotnet", "AuctionService.dll"]

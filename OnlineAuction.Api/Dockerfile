FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY OnlineAuction.Api.csproj ./
RUN dotnet restore OnlineAuction.Api.csproj

COPY . .
RUN dotnet publish OnlineAuction.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OnlineAuction.Api.dll"]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/LocalBuka.API/LocalBuka.API.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:10000
ENV ConnectionStrings__Default="Data Source=/tmp/localbuka.db"
EXPOSE 10000
USER app
ENTRYPOINT ["dotnet", "LocalBuka.API.dll"]

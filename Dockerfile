FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EquipmentLoans.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release --no-restore -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /publish .
COPY docker-start.sh /usr/local/bin/serc-start
ENV ASPNETCORE_HTTP_PORTS=8080 Loans__DataPath=/var/lib/serc
EXPOSE 8080
ENTRYPOINT ["sh", "/usr/local/bin/serc-start"]

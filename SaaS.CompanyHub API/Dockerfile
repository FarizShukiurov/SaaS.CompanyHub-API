# Build stage
 FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
 ARG BUILD_CONFIGURATION=Release
 WORKDIR /src
 
 COPY ["SaaS.CompanyHub API/SaaS.CompanyHub API.csproj", "SaaS.CompanyHub API/"]
 RUN dotnet restore "SaaS.CompanyHub API/SaaS.CompanyHub API.csproj"
 
 COPY . .
 WORKDIR "/src/SaaS.CompanyHub API"
 RUN dotnet publish "SaaS.CompanyHub API.csproj" \
     -c $BUILD_CONFIGURATION \
     -o /app/publish \
     /p:UseAppHost=false
 
 # Runtime stage
 FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
 WORKDIR /app
 
 ENV ASPNETCORE_HTTP_PORTS=8080 \
     ASPNETCORE_URLS=http://+:8080
 
 RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
 USER appuser
 
 COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "SaaS.CompanyHub API.dll"]

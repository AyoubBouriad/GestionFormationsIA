FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/GestionFormationsIA.Web/GestionFormationsIA.Web.csproj", "src/GestionFormationsIA.Web/"]
RUN dotnet restore "src/GestionFormationsIA.Web/GestionFormationsIA.Web.csproj"
COPY . .
RUN dotnet publish "src/GestionFormationsIA.Web/GestionFormationsIA.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
RUN mkdir -p /app/data/keys
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GestionFormationsIA.Web.dll"]

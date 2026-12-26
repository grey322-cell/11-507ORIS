# 1. Этап сборки (SDK .NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем csproj и восстанавливаем пакеты (Npgsql и т.д.)
COPY HttpServer.csproj ./
RUN dotnet restore --verbosity normal

# Копируем остальной код и публикуем
COPY . ./
RUN dotnet publish -c Release -o /app/out

# 2. Этап запуска (лёгкий Runtime .NET 10)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/out ./

EXPOSE 5000
ENTRYPOINT ["dotnet", "HttpServer.dll"]
# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем глобальные props
COPY Directory.Build.props .

# Копируем csproj проекта
COPY NotificationService/NotificationService.API/*.csproj NotificationService.API/

# Восстанавливаем зависимости
RUN dotnet restore NotificationService.API/NotificationService.API.csproj

# Копируем весь код
COPY NotificationService/. .

WORKDIR /src/NotificationService.API
RUN dotnet publish -c Release -o /app

# Этап запуска
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "NotificationService.API.dll"]
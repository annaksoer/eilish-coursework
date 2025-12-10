# 1. Етап збірки (Build)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копіюємо файл проєкту і відновлюємо залежності
COPY ["EilishFragrances.Models/EilishFragrances.Models.csproj", "EilishFragrances.Models/"]
RUN dotnet restore "EilishFragrances.Models/EilishFragrances.Models.csproj"

# Копіюємо решту файлів
COPY . .
WORKDIR "/src/EilishFragrances.Models"
RUN dotnet build "EilishFragrances.Models.csproj" -c Release -o /app/build

# Публікуємо проєкт
FROM build AS publish
RUN dotnet publish "EilishFragrances.Models.csproj" -c Release -o /app/publish

# 2. Етап запуску (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Вказуємо порт, який очікує Render (зазвичай 80 або змінна PORT)
ENV ASPNETCORE_URLS=http://+:8080

# Запускаємо програму (замініть на назву вашого DLL файлу!)
ENTRYPOINT ["dotnet", "EilishFragrances.Models.dll"]
# 1. مرحلة البناء والتجميع (Build Stage)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# نسخ ملف المشروع وعمل Restore للمكتبات
COPY ["StudentDeliverySystem.csproj", "./"]
RUN dotnet restore "StudentDeliverySystem.csproj"

# نسخ باقي ملفات الكود وبناء المشروع
COPY . .
RUN dotnet build "StudentDeliverySystem.csproj" -c Release -o /app/build

# 2. مرحلة النشر (Publish Stage)
FROM build AS publish
RUN dotnet publish "StudentDeliverySystem.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 3. البيئة النهائية للتشغيل (Runtime Stage)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# إخبار السيرفر بالبورت الافتراضي لـ Render
ENV ASPNETCORE_URLS=http://+:10000

ENTRYPOINT ["dotnet", "StudentDeliverySystem.dll"]

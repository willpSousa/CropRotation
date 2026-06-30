FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["CropRotation.Api/CropRotation.Api.csproj", "CropRotation.Api/"]
COPY ["CropRotation.Application/CropRotation.Application.csproj", "CropRotation.Application/"]
COPY ["CropRotation.Domain/CropRotation.Domain.csproj", "CropRotation.Domain/"]
COPY ["CropRotation.Infrastructure/CropRotation.Infrastructure.csproj", "CropRotation.Infrastructure/"]
RUN dotnet restore "CropRotation.Api/CropRotation.Api.csproj"
COPY . .
WORKDIR /src/CropRotation.Api
RUN dotnet build "CropRotation.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CropRotation.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CropRotation.Api.dll"]

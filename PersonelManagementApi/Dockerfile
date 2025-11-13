# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PersonelManagementApi/PersonelManagementApi.csproj", "PersonelManagementApi/"]
COPY ["PersonelManagement.Core.Model/PersonelManagement.Core.Model.csproj", "PersonelManagement.Core.Model/"]
COPY ["PersonelManagement.Core/PersonelManagement.Core.csproj", "PersonelManagement.Core/"]
COPY ["PersonelManagement.Domain/PersonelManagement.Domain.csproj", "PersonelManagement.Domain/"]
COPY ["PersonelManagement.Core.DataSource/PersonelManagement.Core.DataSource.csproj", "PersonelManagement.Core.DataSource/"]
COPY ["sharemodels/GetWay.Share.Model/GetWay.Share.Model.csproj", "sharemodels/GetWay.Share.Model/"]
COPY ["sharemodels/hrboxhelper/HRBoxLibrary.Helper/HRBoxLibrary.Helper.csproj", "sharemodels/hrboxhelper/HRBoxLibrary.Helper/"]
COPY ["PersonelManagement.Core.Service/PersonelManagement.Core.Service.csproj", "PersonelManagement.Core.Service/"]
COPY ["PersonelManagement.Infrastructure.DAL/PersonelManagement.Infrastructure.DAL.csproj", "PersonelManagement.Infrastructure.DAL/"]
RUN dotnet restore "./PersonelManagementApi/PersonelManagementApi.csproj"
COPY . .
WORKDIR "/src/PersonelManagementApi"
RUN dotnet build "./PersonelManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PersonelManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PersonelManagementApi.dll"]
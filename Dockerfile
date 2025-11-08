# Sử dụng image .NET SDK để build ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Sao chép toàn bộ solution vào container
COPY . ./

# Restore và build ứng dụng
RUN dotnet restore Demo_CW_AMD.csproj
RUN dotnet publish Demo_CW_AMD.csproj -c Release -o out

# Sử dụng image .NET runtime để chạy
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Cổng mặc định của ASP.NET Core
EXPOSE 8080

# Chạy ứng dụng
ENTRYPOINT ["dotnet", "Demo_CW_AMD.dll"]

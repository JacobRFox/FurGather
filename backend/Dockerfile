FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY FurGather.Api/FurGather.Api.csproj FurGather.Api/
Copy FurGather.Core/FurGather.Core.csproj FurGather.Core/
RUN dotnet restore FurGather.Api
COPY . .
RUN dotnet publish FurGather.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
run mkdir /data && chown $APP_UID /data
USER $APP_UID
ENTRYPOINT ["dotnet", "FurGather.Api.dll"]


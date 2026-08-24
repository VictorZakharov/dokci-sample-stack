FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /source
COPY Sample.Api.csproj .
RUN dotnet restore
COPY Program.cs .
RUN dotnet publish --no-restore --configuration Release --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
RUN apk add --no-cache curl
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Sample.Api.dll"]

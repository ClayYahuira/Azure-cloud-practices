FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/RealFriends.Functions/RealFriends.Functions.csproj", "src/RealFriends.Functions/"]
RUN dotnet restore "src/RealFriends.Functions/RealFriends.Functions.csproj"
COPY . .
RUN dotnet publish "src/RealFriends.Functions/RealFriends.Functions.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0 AS final
ENV AzureWebJobsScriptRoot=/home/site/wwwroot
ENV AzureFunctionsJobHost__Logging__Console__IsEnabled=true
COPY --from=build /app/publish /home/site/wwwroot
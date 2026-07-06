FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY *.sln .
COPY ShopFlow.Domain/*.csproj ./ShopFlow.Domain/
COPY ShopFlow.Application/*.csproj ./ShopFlow.Application/
COPY ShopFlow.Infrastructure/*.csproj ./ShopFlow.Infrastructure/
COPY ShopFlowAPI/*.csproj ./ShopFlowAPI/

RUN dotnet restore ShopFlowAPI/ShopFlowAPI.csproj

COPY . .
RUN dotnet publish ShopFlowAPI/ShopFlowAPI.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ShopFlowAPI.dll"]
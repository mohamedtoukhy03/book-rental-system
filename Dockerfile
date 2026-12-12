# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Debug
WORKDIR /src
COPY ["BookRentalSystem.Presentation/BookRentalSystem.Presentation.csproj", "BookRentalSystem.Presentation/"]
COPY ["BookRentalSystem.Business/BookRentalSystem.Business.csproj", "BookRentalSystem.Business/"]
COPY ["BookRentalSystem.DataAccess/BookRentalSystem.DataAccess.csproj", "BookRentalSystem.DataAccess/"]
RUN dotnet restore "./BookRentalSystem.Presentation/BookRentalSystem.Presentation.csproj"
COPY . .
WORKDIR "/src/BookRentalSystem.Presentation"
RUN dotnet build "./BookRentalSystem.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore


FROM base AS final
WORKDIR /app
COPY --from=build /app/build .
ENTRYPOINT ["dotnet", "BookRentalSystem.Presentation.dll"]
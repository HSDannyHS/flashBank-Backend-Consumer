
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY FlashBank.sln ./
COPY FlashBank.Api/FlashBank.Api.csproj FlashBank.Api/
COPY FlashBank.Application/FlashBank.Application.csproj FlashBank.Application/
COPY FlashBank.Domain/FlashBank.Domain.csproj FlashBank.Domain/
COPY FlashBank.Infrastructure/FlashBank.Infrastructure.csproj FlashBank.Infrastructure/
COPY FlashBank.IoC/FlashBank.IoC.csproj FlashBank.IoC/
COPY FlashBank.Utils/FlashBank.Utils.csproj FlashBank.Utils/
COPY FlashBank.UnitTest/FlashBank.UnitTest.csproj FlashBank.UnitTest/

RUN dotnet restore FlashBank.sln

COPY . .

RUN dotnet publish FlashBank.Api/FlashBank.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser

COPY --from=build /app/publish .

RUN chown -R appuser:appgroup /app
USER appuser

EXPOSE 8080

ENTRYPOINT ["dotnet", "FlashBank.Api.dll"]

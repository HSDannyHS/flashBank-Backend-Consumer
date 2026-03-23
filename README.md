# FlashBank Backend Consumer

Servicio backend de FlashBank basado en **.NET 9** con arquitectura limpia. Actúa como consumidor Kafka para procesar transacciones bancarias, utilizando PostgreSQL como base de datos principal y Redis como caché.

---

## Tabla de contenidos

- [Requisitos previos](#requisitos-previos)
- [Variables de entorno](#variables-de-entorno)
- [Instalación local](#instalación-local)
- [Ejecución con Docker](#ejecución-con-docker)
- [Estructura del proyecto](#estructura-del-proyecto)

---

## Requisitos previos

| Herramienta | Versión mínima | Descripción |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/9.0) | 9.0 | SDK para compilar y ejecutar el proyecto |
| [PostgreSQL](https://www.postgresql.org/download/) | 14+ | Base de datos relacional |
| [Redis](https://redis.io/download/) | 7+ | Caché en memoria |
| [Apache Kafka](https://kafka.apache.org/downloads) | 3+ | Broker de mensajería (o acceso a Confluent Cloud) |
| [Docker](https://docs.docker.com/get-docker/) | 24+ | Opcional — para ejecutar con contenedor |
| [Docker Compose](https://docs.docker.com/compose/install/) | 2+ | Opcional — para levantar dependencias localmente |

---

## Variables de entorno

El proyecto utiliza `DotNetEnv` para leer un archivo `.env` en la raíz del proyecto. Crea el archivo `.env` con las siguientes variables:

```env
# Base de datos PostgreSQL
DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=flashbank;Username=postgres;Password=tu_password

# Redis
REDIS_HOST=localhost
REDIS_PORT=6379
REDIS_PASSWORD=tu_password_redis

# Kafka / Confluent Cloud
KAFKA_BOOTSTRAP_SERVERS=pkc-xxxxx.us-east1.gcp.confluent.cloud:9092
KAFKA_SASL_USERNAME=TU_API_KEY
KAFKA_SASL_PASSWORD=TU_API_SECRET
```

> Los valores de Kafka, Redis y la base de datos también pueden configurarse directamente en `appsettings.json` bajo las secciones `Kafka` y `Redis`.

---

## Instalación local

### 1. Clonar el repositorio

```bash
git clone https://github.com/HSDannyHS/flashBank-Backend-Consumer.git
cd flashBank-Backend-Consumer
```

### 2. Restaurar dependencias

```bash
dotnet restore FlashBank.sln
```

### 3. Configurar variables de entorno

Copia el ejemplo y completa los valores:

```bash
cp .env.example .env
# Edita .env con tus credenciales reales
```


> Requiere tener instalado `dotnet-ef`:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 4. Ejecutar el proyecto

```bash
dotnet run --project FlashBank.Api
```

La API estará disponible en `http://localhost:5071` (o el puerto definido en `launchSettings.json`).  
La API estará disponible en `https://localhost:7089` (o el puerto definido en `launchSettings.json`).  
Swagger UI: `http://localhost:5071/swagger` `http://localhost:7089/swagger`

---

## Ejecución con Docker

### Construir la imagen

```bash
docker build -t flashbank-consumer .
```

### Ejecutar el contenedor

```bash
docker run -p 8080:8080 --env-file .env flashbank-consumer
```

La API estará disponible en `http://localhost:8080`.

### Con Docker Compose (recomendado para desarrollo)

Crea un archivo `docker-compose.yml` en la raíz si deseas levantar todas las dependencias juntas:

```yaml
services:
  api:
    build: .
    ports:
      - "8080:8080"
    env_file:
      - .env
    depends_on:
      - postgres
      - redis

  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: flashbank
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: tu_password
    ports:
      - "5432:5432"

  redis:
    image: redis:7
    ports:
      - "6379:6379"
```

```bash
docker compose up --build
```

---

## Estructura del proyecto

```
FlashBank.sln
├── FlashBank.Api/            # Capa de presentación — controllers y configuración de la app
├── FlashBank.Application/    # Casos de uso, DTOs, interfaces de aplicación
├── FlashBank.Domain/         # Entidades, interfaces de dominio y DTOs de dominio
├── FlashBank.Infrastructure/ # Acceso a datos (PostgreSQL), Kafka consumer, Redis cache
├── FlashBank.IoC/            # Configuración de inyección de dependencias
├── FlashBank.Utils/          # Utilidades compartidas
└── FlashBank.UnitTest/       # Pruebas unitarias
```

### Dependencias principales

| Paquete | Uso |
|---|---|
| `Confluent.Kafka` | Consumidor de mensajes Kafka |
| `Npgsql` + `Dapper` + `EF Core` | Acceso a PostgreSQL |
| `StackExchange.Redis` | Caché con Redis |
| `Serilog` | Logging estructurado |
| `DotNetEnv` | Carga de variables desde `.env` |

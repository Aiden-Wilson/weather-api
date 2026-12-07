# Weather API

ASP.NET Core API с Open-Meteo, кэшем в памяти и статистикой запросов в PostgreSQL.

## Реализовано

### Основное

- [x] Погода на дату, включая историю, и прогноз на 7 дней; геокодинг города.
- [x] Нормализация города и `IMemoryCache` с TTL из конфигурации.
- [x] Запись статистики, топ городов за период и история запросов с пагинацией.
- [x] Локальные PNG-иконки и собственные URL в ответах.
- [x] Валидация, ошибки `400/404/502`, HTTP-таймауты, retry с jitter и логирование.
- [x] Миграции EF Core, Docker Compose, unit-тесты маппинга, кэша и статистики.

### Дополнительно

- [x] `DailyStats`: агрегаты по дням, атомарный UPSERT и транзакция.
- [x] Rate limiting: 60 запросов/мин на IP для погоды и статистики.
- [x] ETag / `304`, `Cache-Control`, Circuit Breaker.
- [x] Refresh-ahead через очередь и `BackgroundService`.
- [x] Swagger UI, `/health/live` и `/health/ready`.

### Не реализовано из необязательных бонусов

- [ ] Поиск городов с подсказками: `/api/cities/search?q=mal`.
- [ ] JSON-данные гистограммы температур: `/api/weather/{city}/week/chart`.

## Требования

Docker с Compose и .NET 10 SDK для миграций, локального запуска и тестов.

## Запуск через Docker Compose

Команды выполняются из папки проекта API:

```text
cd "Weather API"
```

Скопируйте `.env.example` в `.env` и задайте `POSTGRES_DB`,
`POSTGRES_USER`, `POSTGRES_PASSWORD`.

При первом запуске поднимите БД и настройте User Secrets для миграций
с компьютера. Подставьте название базы, пользователя и пароль из `.env`:

```text
docker compose up -d --wait postgres
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=weatherdb"
dotnet user-secrets set "Database:Username" "weatheruser"
dotnet user-secrets set "Database:Password" "<your_password>"
```

Если `dotnet-ef` ещё не установлен:

```text
dotnet tool install --global dotnet-ef --version 10.0.14
```

Если он уже установлен — `dotnet tool update --global dotnet-ef --version 10.0.14`.

Примените миграции и запустите API:

```text
dotnet ef database update -- --environment Development
docker compose up --build -d
```

Миграции автоматически не применяются. API ждёт готовности PostgreSQL
и получает параметры подключения через окружение Compose; User Secrets
используются только для EF CLI и локального запуска.

- [Swagger UI](http://localhost:8080/swagger)
- [Liveness](http://localhost:8080/health/live) · [Readiness БД](http://localhost:8080/health/ready)
- Состояние: `docker compose ps`; логи: `docker compose logs api`.
- Остановка: `docker compose stop`.

Данные БД сохраняются в volume `postgres_data`.
`POSTGRES_*` применяются только при первой инициализации базы.
В Compose задано окружение Development; Swagger доступен в этом окружении.

## Локальный запуск API

После настройки User Secrets и миграций, из папки проекта API:

```text
docker compose up -d --wait postgres
dotnet run --launch-profile http
```

Swagger: http://localhost:5202/swagger. БД — `localhost:5432`;
внутри Compose API подключается к `postgres:5432`.

## Тесты

Из корня решения; локально запущенный API перед пересборкой остановите:

```text
dotnet test "Weather_API.Tests/Weather_API.Tests.csproj"
```

Unit-тестам запущенные API и БД не требуются.

## Конфигурация

Значения по умолчанию — в `Weather API/appsettings.json`.
Для локального запуска доступны User Secrets; переменные окружения
имеют приоритет над ними и `appsettings.json`.
В именах переменных `__` соответствует `:` в .NET.

В `.env` задаются `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`.
Compose использует их для PostgreSQL и передаёт соответствующие настройки API:

| Переменная | Назначение |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Строка подключения; в Compose задаётся через `POSTGRES_DB` с `Host=postgres` |
| `Database__Username`, `Database__Password` | Compose подставляет `POSTGRES_USER` и `POSTGRES_PASSWORD` из `.env` |
| `CacheExpirationMinutes` | TTL серверного кэша, по умолчанию 30 минут |
| `OpenMeteo__ForecastUrl` | URL API прогноза |
| `OpenMeteo__ArchiveUrl` | URL API исторической погоды |
| `OpenMeteo__GeocodingUrl` | URL геокодинга городов |
| `OpenMeteo__TimeoutSeconds` | `5` — общий таймаут HTTP-вызова, включая повторы и задержки, в секундах |
| `OpenMeteo__RetryCount` | `2` — число повторов после первой попытки |
| `OpenMeteo__RetryDelayMs` | `200` — базовая задержка повторов с exponential backoff, в миллисекундах |
| `OpenMeteo__UseJitter` | `true` — случайная составляющая задержек повторов |
| `ASPNETCORE_ENVIRONMENT` | `Development` в Compose; Swagger UI доступен в этом окружении |
| `ASPNETCORE_HTTP_PORTS` | `8080` — HTTP-порт приложения внутри контейнера |

Для переопределения дополнительных настроек через Compose добавьте переменные
в `api.environment`. Произвольные записи в `.env` автоматически в API не передаются.
Таймаут отдельной попытки Polly задан в коде: 2 секунды.
Серверный TTL задаётся в минутах и независим от HTTP `Cache-Control`.

## Примеры запросов

Для Compose используется порт 8080; для локального `dotnet run` — 5202.

```text
curl "http://localhost:8080/api/weather/Malaga?date=2025-09-19"
curl "http://localhost:8080/api/weather/Malaga/week"
curl "http://localhost:8080/api/stats/top-cities?from=2026-12-01&to=2026-12-31&limit=5"
curl "http://localhost:8080/api/stats/requests?from=2026-12-01&to=2026-12-31&page=1&pageSize=10"
```

В статистике `from/to` — даты обращений в UTC включительно, а не даты прогноза.
Замените период на актуальный. Иконки: `/static/icons/{code}.png`.

Реальные JSON-ответы: [на дату](docs/examples/weather-day.json) ·
[на неделю](docs/examples/weather-week.json).

## Скриншоты Swagger

Порты на скриншотах относятся к запуску через Visual Studio.

Погода на выбранную дату:

![Дневной прогноз](docs/screenshots/swagger-weather-day.png)

Прогноз на неделю:

![Недельный прогноз](docs/screenshots/swagger-weather-week.png)

# Weather API

ASP.NET Core API для получения погоды на выбранную дату
и прогноза на семь дней. Данные предоставляет Open-Meteo.
Результаты кэшируются в памяти, статистика запросов
сохраняется в PostgreSQL.

## Статус реализации

### Основной функционал

- [x] Погода на выбранную дату: `GET /api/weather/{city}?date=YYYY-MM-DD`.
- [x] Прогноз на семь дней: `GET /api/weather/{city}/week`.
- [x] Геокодинг города и получение прогноза / исторических данных через Open-Meteo.
- [x] Нормализация города: обрезка крайних пробелов, нижний регистр, схлопывание повторных пробелов.
- [x] Серверный кэш `IMemoryCache` с ключами по провайдеру, городу, дате и типу запроса; TTL из конфигурации.
- [x] Сохранение статистики успешных ответов `200` / `304` в PostgreSQL, включая `cacheHit`, HTTP-статус и время выполнения сервиса.
- [x] Топ городов за период: `GET /api/stats/top-cities`.
- [x] История запросов с фильтрацией по периоду и пагинацией: `GET /api/stats/requests`.
- [x] Маппинг погодных кодов и локальные PNG-иконки: `GET /static/icons/{code}.png`; собственные URL иконок в ответах.
- [x] Валидация параметров и дат; обработка ошибок `400`, `404`, `502`.
- [x] Таймауты HTTP-вызовов, повторы с exponential backoff и jitter.
- [x] Логирование попаданий / промахов кэша, обращений к провайдеру и ошибок.
- [x] Настройки через `appsettings.json`, User Secrets и переменные окружения.
- [x] Миграции EF Core, Dockerfile и Compose для PostgreSQL.
- [x] Unit-тесты маппинга кодов / иконок, кэша, очереди обновления и middleware статистики.
- [x] README с конфигурацией, миграциями, локальным запуском, Docker-командами и примерами запросов.

### Дополнительный функционал

- [x] Ежедневная агрегирующая таблица `DailyStats` для топов; атомарный UPSERT и транзакция с записью запроса.
- [x] Rate limiting: 60 запросов в минуту на IP для контроллеров погоды и статистики.
- [x] ETag / `If-None-Match` для погоды, ответ `304`; `Cache-Control` для погоды и статики.
- [x] Circuit Breaker для внешних HTTP-вызовов.
- [x] Refresh-ahead через ограниченную очередь `Channel` и `BackgroundService`, с защитой от повторной постановки одного задания.
- [x] Health checks: `/health/live` и `/health/ready` с проверкой подключения к PostgreSQL.
- [x] Swagger UI со схемами ответов погоды и статистики, описаниями иконок и health checks; примеры ответов `Healthy` / `Unhealthy`.
- [ ] Поиск городов с подсказками: `/api/cities/search?q=mal`.
- [ ] Данные гистограммы температур: `/api/weather/{city}/week/chart`.

Неотмеченные пункты дополнительного функционала — необязательные бонусы ТЗ.

## Требования

- .NET 10 SDK.
- Docker с Docker Compose для запуска PostgreSQL.

## Настройка и запуск PostgreSQL

Требуется запущенный Docker с поддержкой Compose.
Команды выполняются из папки проекта API:

```text
cd "Weather API"
```

Скопируйте `.env.example` в `.env`, задайте `POSTGRES_DB`,
`POSTGRES_USER` и `POSTGRES_PASSWORD`.

Настройте API через User Secrets, используя значения из `.env`:

```text
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=weatherdb"
dotnet user-secrets set "Database:Username" "weatheruser"
dotnet user-secrets set "Database:Password" "<your_password>"
```

User Secrets загружаются в окружении Development.
Приложение не читает `.env` автоматически.

Запустите PostgreSQL 18:

```text
docker compose up -d postgres
```

Проверка состояния и логов:

```text
docker compose ps
docker compose logs postgres
```

Данные сохраняются в volume `postgres_data`.
Настройки `POSTGRES_*` применяются только при первой инициализации базы.

## Применение миграций

Команды выполняются из папки проекта API. PostgreSQL должен быть запущен.

Если `dotnet-ef` ещё не установлен:

```text
dotnet tool install --global dotnet-ef --version 10.0.14
```

Если инструмент уже установлен, обновите его до версии проекта:

```text
dotnet tool update --global dotnet-ef --version 10.0.14
```

Примените существующие миграции. Окружение Development указано явно
для загрузки User Secrets:

```text
dotnet ef database update -- --environment Development
```

## Запуск API

Из папки проекта API:

```text
dotnet run --launch-profile http
```

Профиль `http` запускает приложение в окружении Development.

- API: http://localhost:5202
- Swagger UI: http://localhost:5202/swagger
- Liveness: http://localhost:5202/health/live
- Readiness (подключение к БД): http://localhost:5202/health/ready

## Запуск тестов

Перед запуском остановите локальный API: при пересборке на Windows
его исполняемый файл может быть занят работающим процессом.

Из корня решения:

```text
dotnet test "Weather_API.Tests/Weather_API.Tests.csproj"
```

Для текущих unit-тестов запуск API и PostgreSQL не требуется.

## Конфигурация

Общие настройки находятся в `Weather API/appsettings.json`.
В Development их можно переопределять через User Secrets,
в любом окружении — через переменные окружения.
В именах переменных `__` соответствует разделителю `:` в конфигурации .NET.

| Переменная окружения | Значение по умолчанию / назначение |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Строка подключения без учётных данных; для локального API используйте `Host=localhost;Port=5432;Database=weatherdb` |
| `Database__Username` | Пользователь PostgreSQL; должен совпадать с `POSTGRES_USER` |
| `Database__Password` | Пароль PostgreSQL; должен совпадать с `POSTGRES_PASSWORD` |
| `CacheExpirationMinutes` | `30` — TTL серверного кэша в минутах |
| `OpenMeteo__ForecastUrl` | `https://api.open-meteo.com/v1/forecast` |
| `OpenMeteo__ArchiveUrl` | `https://archive-api.open-meteo.com/v1/archive` |
| `OpenMeteo__GeocodingUrl` | `https://geocoding-api.open-meteo.com/v1/search` |
| `OpenMeteo__RetryCount` | `2` — число повторов после первой попытки |
| `OpenMeteo__RetryDelayMs` | `200` — базовая задержка повторов; используется exponential backoff |
| `OpenMeteo__TimeoutSeconds` | `5` — общий таймаут одного HTTP-вызова с повторами и задержками |
| `OpenMeteo__UseJitter` | `true` — случайная составляющая задержек повторов |
| `ASPNETCORE_ENVIRONMENT` | `Development` для локальной проверки со Swagger; `Production` для размещения |
| `ASPNETCORE_HTTP_PORTS` | `8080` — HTTP-порт внутри контейнера в примере ниже |

Таймаут отдельной попытки Polly — 2 секунды, задан в коде.
Серверный кэш (`IMemoryCache`, TTL 30 минут) и HTTP-заголовок
`Cache-Control` (сейчас `max-age=30`, в секундах) настраиваются отдельно.
Кэш хранится в памяти процесса и очищается при его перезапуске.

Для Compose используются `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`
из `.env`. Эти имена сами по себе не задают настройки подключения API.

## Запуск API в Docker

Сначала настройте `.env`, User Secrets и примените миграции по инструкции выше.
Миграции при старте контейнера автоматически не применяются.
В Compose описан PostgreSQL; контейнер API запускается отдельно.

Добавьте в локальный `Weather API/.env` параметры API, согласовав название
базы, пользователя и пароль с `POSTGRES_*`:

```dotenv
ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=weatherdb
Database__Username=weatheruser
Database__Password=<your_password>
```

В этой строке подключения `postgres` — имя сервиса БД в Docker-сети.
Для API, запущенного на компьютере, используется `localhost`.

Из **корня решения** запустите БД с явным именем Compose-проекта
и соберите образ API. Контекст сборки — корень решения:

```text
docker compose -p weatherapi --env-file "Weather API/.env" -f "Weather API/docker-compose.yaml" up -d postgres
docker build -t weather-api:local -f "Weather API/Dockerfile" .
```

После готовности PostgreSQL запустите API в той же сети:

```text
docker run --rm --name weather-api-demo --network weatherapi_default -p 8080:8080 --env-file "Weather API/.env" -e ASPNETCORE_ENVIRONMENT=Development -e ASPNETCORE_HTTP_PORTS=8080 weather-api:local
```

`--env-file` передаёт параметры из `.env` в окружение контейнера.
User Secrets с компьютера в контейнер автоматически не передаются.
Для локальной демонстрации выбран Development, чтобы был доступен Swagger.

- API: http://localhost:8080
- Swagger UI: http://localhost:8080/swagger
- Liveness: http://localhost:8080/health/live
- Readiness: http://localhost:8080/health/ready

Для запуска в Production замените значение `ASPNETCORE_ENVIRONMENT`
на `Production`; Swagger UI в этом окружении отключён.

Остановка API из другого терминала:

```text
docker stop weather-api-demo
```

## Примеры запросов

Ниже используется локальный API на порту 5202.
Для контейнера замените порт на 8080.

Погода на историческую дату:

```text
curl "http://localhost:5202/api/weather/Malaga?date=2025-09-19"
```

Прогноз на семь дней, начиная с текущей даты UTC:

```text
curl "http://localhost:5202/api/weather/Malaga/week"
```

Топ городов и история запросов:

```text
curl "http://localhost:5202/api/stats/top-cities?from=2026-12-01&to=2026-12-31&limit=5"
curl "http://localhost:5202/api/stats/requests?from=2026-12-01&to=2026-12-31&page=1&pageSize=10"
```

Для статистики `from` и `to` включительно задают диапазон дат обращений
в UTC, а не дат прогноза. Замените диапазон на актуальный для проверки.
Пустая выборка возвращается как `[]`.

Проверки состояния:

```text
curl "http://localhost:5202/health/live"
curl "http://localhost:5202/health/ready"
```

`live` проверяет доступность приложения; `ready` — подключение к PostgreSQL.
Успешная проверка возвращает `200` и текст `Healthy`, неуспешная — `503`.

Локальная PNG-иконка:

```text
http://localhost:5202/static/icons/clear.png
```

Дневной ответ содержит `city`, `date`, `condition`, `temperatureC`, `iconUrl`,
`source`, `fetchedAt`. Недельный — `city`, массив `days`, `source`, `fetchedAt`;
каждый день содержит дату, состояние, температуру и URL иконки.

### Проверка кэша и ETag

Повторите одинаковый запрос погоды до истечения TTL и проверьте
`cacheHit` в истории запросов. После заполнения кэша повторное обращение
должно использовать сохранённые данные. После 80% TTL попадание в кэш
может дополнительно поставить фоновое обновление в очередь.

Для проверки ETag сохраните заголовок `ETag` успешного ответа и передайте
его в `If-None-Match` следующего запроса к тому же URL.
При совпадении вернётся `304 Not Modified` без тела ответа.

### Ошибки

| HTTP-статус | Причина |
| --- | --- |
| `400` | Некорректные параметры или неподдерживаемая дата |
| `404` | Город не найден |
| `429` | Превышен лимит 60 запросов в минуту с одного IP к контроллерам погоды и статистики |
| `502` | Ошибка или таймаут внешнего API, открытый Circuit Breaker |

Пример ответа при неверном формате даты:

```json
{
  "error": "Invalid date format"
}
```

## Примеры работы

Погода на выбранную дату в Swagger UI:

![Дневной прогноз в Swagger UI](docs/screenshots/swagger-weather-day.png)

Прогноз на неделю в Swagger UI:

![Недельный прогноз в Swagger UI](docs/screenshots/swagger-weather-week.png)

Реальные JSON-ответы, сохранённые при проверке API:

- [Погода на дату: Malaga, 2025-09-19](docs/examples/weather-day.json).
- [Прогноз на неделю: Malaga](docs/examples/weather-week.json).

## Документация

- [Конфигурация ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)
- [Сети Docker Compose](https://docs.docker.com/compose/how-tos/networking/)
- [Параметры docker run](https://docs.docker.com/reference/cli/docker/container/run/)

# Developer Landing Backend API

Backend-сервис для лендинг-страницы разработчика. API принимает контактные заявки, валидирует их, применяет rate limiting с файловым хранилищем, анализирует заявку через OpenAI при наличии конфигурации, отправляет SMTP-уведомление, обновляет агрегированные метрики и предоставляет endpoints для health-check и метрик.

## Требования

- .NET 8 SDK
- SMTP-учетные данные для реальной отправки email
- OpenAI API key только если нужен AI-анализ через провайдера

## Запуск

Восстановить зависимости, собрать и запустить проект:

```powershell
dotnet restore DeveloperLandingBackend.sln
dotnet build DeveloperLandingBackend.sln
dotnet run --project src/DeveloperLandingBackend.Api
```

Swagger включен в окружении Development и доступен по URL, который выводит ASP.NET Core, обычно:

```text
https://localhost:7221/swagger
```

Если запуск выполнен командой без явного launch profile:

```powershell
dotnet run --project src/DeveloperLandingBackend.Api
```

то приложение может стартовать на HTTP-порту из `launchSettings.json`:

```text
http://localhost:5104
```

Это нормально, что консоль после строки `Building...` не возвращает prompt: запущенный backend продолжает работать и держит процесс активным. Чтобы остановить сервер, нажмите `Ctrl+C`.

## Конфигурация

Нечувствительные значения по умолчанию находятся в `src/DeveloperLandingBackend.Api/appsettings.json`, а переопределения для разработки - в `src/DeveloperLandingBackend.Api/appsettings.Development.json`.

Для значений, зависящих от окружения, и учетных данных используйте переменные окружения или user secrets:

```powershell
dotnet user-secrets init --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:Username" "your-smtp-username" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:Password" "your-smtp-password" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "OpenAI:ApiKey" "your-openai-api-key" --project src/DeveloperLandingBackend.Api
```

Полный список переменных окружения указан в `.env.example`. Не коммитятся реальные SMTP-учетные данные, OpenAI-ключи и другие секреты.

## Настройка SMTP

SMTP нужен, чтобы сервис мог отправить письмо разработчику после успешной заявки. Без SMTP endpoint `/api/contact` пройдет validation, rate limit и AI analysis, но завершится ошибкой `500` на этапе email delivery. Это ожидаемое поведение: заявка считается принятой только если email реально отправлен.

Не записывайте реальные пароли в `appsettings.json`. Для локальной разработки используйте user secrets:

Сначала один раз инициализируйте user secrets для API-проекта:

```powershell
dotnet user-secrets init --project src/DeveloperLandingBackend.Api
```

Эта команда добавит в `src/DeveloperLandingBackend.Api/DeveloperLandingBackend.Api.csproj` свойство `UserSecretsId`. Это не пароль и не секрет, а только идентификатор локального хранилища секретов. Его можно хранить в репозитории.

После этого можно записывать значения:

```powershell
dotnet user-secrets set "Email:Host" "smtp.gmail.com" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:Port" "587" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:From" "your-email@gmail.com" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:To" "your-email@gmail.com" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:Username" "your-email@gmail.com" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "Email:Password" "your-app-password" --project src/DeveloperLandingBackend.Api
```

Если выполнить `dotnet user-secrets set` до `dotnet user-secrets init`, .NET выдаст ошибку о том, что в проекте не найден `UserSecretsId`.

Для Gmail обычно нужен не обычный пароль от аккаунта, а App Password. Его можно создать в Google Account при включенной двухфакторной аутентификации.

Примеры SMTP-серверов:

```text
Gmail:   smtp.gmail.com      port 587
Yandex:  smtp.yandex.ru      port 587
Mail.ru: smtp.mail.ru        port 587
Office:  smtp.office365.com  port 587
```

Что означают настройки:

- `Email:Host`: SMTP-сервер.
- `Email:Port`: SMTP-порт, обычно `587`.
- `Email:From`: адрес отправителя.
- `Email:To`: адрес, на который будут приходить заявки.
- `Email:Username`: SMTP-логин, часто совпадает с email.
- `Email:Password`: SMTP-пароль или App Password.

После настройки перезапустите backend и проверьте health:

```powershell
curl http://localhost:5104/api/health
```

Если SMTP настроен, поле `emailConfigured` станет `true`.

## Настройка AI

AI нужен, чтобы сервис автоматически разобрал входящую заявку:

- определил тип обращения: `job_offer`, `project_request`, `question`, `spam` или `other`;
- определил настроение: `positive`, `neutral` или `negative`;
- подготовил короткий черновик ответа.

AI не является обязательным для работы сервиса. Если OpenAI не настроен или временно недоступен, сервис использует fallback: ставит `classification = other`, `sentiment = neutral`, добавляет стандартный черновик ответа и продолжает обработку заявки. Такой fallback не вызывает HTTP `500`; ошибка `500` возникает, например, если не удалось отправить email через SMTP.

Не записывайте OpenAI API key в `appsettings.json`. Для локальной разработки используйте user secrets:

```powershell
dotnet user-secrets init --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "OpenAI:ApiKey" "your-openai-api-key" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "OpenAI:Model" "gpt-4o-mini" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "OpenAI:Endpoint" "https://api.openai.com/v1/chat/completions" --project src/DeveloperLandingBackend.Api
dotnet user-secrets set "OpenAI:TimeoutSeconds" "10" --project src/DeveloperLandingBackend.Api
```

Если `dotnet user-secrets init` уже выполнялся для SMTP, повторно выполнять его не нужно. Достаточно добавить значения `OpenAI:*`.

Что означают настройки:

- `OpenAI:ApiKey`: API-ключ OpenAI.
- `OpenAI:Model`: модель для анализа заявки.
- `OpenAI:Endpoint`: endpoint OpenAI Chat Completions API.
- `OpenAI:TimeoutSeconds`: сколько секунд ждать ответ OpenAI перед fallback.

После настройки перезапустите backend и проверьте health:

```powershell
curl http://localhost:5104/api/health
```

Если OpenAI настроен, поле `aiConfigured` станет `true`:

```json
{
  "status": "healthy",
  "metricsStorage": "ready",
  "rateLimitStorage": "ready",
  "emailConfigured": true,
  "aiConfigured": true,
  "fallbackAvailable": true
}
```

Проверить AI можно через обычную контактную заявку. Для PowerShell удобнее использовать `Invoke-RestMethod`:

```powershell
$body = @{
  name = "Иван Петров"
  phone = "+7 999 123-45-67"
  email = "ivan@example.com"
  comment = "Здравствуйте, я хотел бы обсудить проект по разработке бэкенда для моей компании."
} | ConvertTo-Json

Invoke-RestMethod `
  -Method Post `
  -Uri "http://localhost:5104/api/contact" `
  -ContentType "application/json; charset=utf-8" `
  -Body $body
```

Если AI сработал, в ответе будет `usedAiFallback: false`. Если OpenAI недоступен, ключ неверный, закончился лимит или ответ пришел в неожиданном формате, будет `usedAiFallback: true`, но заявка все равно продолжит обработку.

Проверить количество fallback-срабатываний можно в метриках:

```powershell
curl http://localhost:5104/api/metrics
```

Если поле `aiFallbacks` растет, посмотрите последние строки лога:

```powershell
Get-Content .\logs\app*.log -Tail 50
```

Важно: текущая AI-интеграция отправляет в OpenAI данные заявки: имя, телефон, email и комментарий. Для публичного production-сервиса стоит заранее решить вопрос приватности: например, отправлять в AI только комментарий или маскировать телефон и email.

## Архитектура

Решение следует требуемой слоистой архитектуре:

- `DeveloperLandingBackend.Api`: controllers, middleware, Swagger, CORS, logging и маппинг HTTP-ответов.
- `DeveloperLandingBackend.Application`: DTO, валидация, application services, orchestration workflow и абстракции.
- `DeveloperLandingBackend.Infrastructure`: интеграция OpenAI через `HttpClient`, SMTP sender и файловые repositories.
- `DeveloperLandingBackend.Domain`: только domain enums и models.
- `DeveloperLandingBackend.Tests`: xUnit unit tests и service-level tests.

Controllers намеренно остаются тонкими. Они привязывают входные данные, делегируют работу application services и маппят результат сервиса в HTTP status codes. Business rules, persistence, SMTP и OpenAI calls находятся вне controllers.

## Примеры API

Если приложение запущено на HTTP-профиле, используйте `http://localhost:5104`. Если запущено на HTTPS-профиле, используйте `https://localhost:7221`.

Отправить контактную заявку:

```bash
curl -X POST "https://localhost:7221/api/contact" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Иван Петров",
    "phone": "+7 999 123-45-67",
    "email": "ivan@example.com",
    "comment": "Здравствуйте, я хотел бы обсудить проект по разработке бэкенда для моей компании."
  }'
```

Успешный ответ означает, что заявка прошла валидацию, rate limit разрешил запрос, AI-анализ завершился успешно или с fallback, email был отправлен, а метрики обновлены.

Health:

```bash
curl "https://localhost:7221/api/health"
```

Metrics:

```bash
curl "https://localhost:7221/api/metrics"
```

Метрики содержат только агрегированные счетчики. Они не раскрывают имена посетителей, телефоны, email-адреса или комментарии.

## Быстрая Проверка Работы

Запустите backend:

```powershell
dotnet run --project src/DeveloperLandingBackend.Api
```

Откройте второе окно PowerShell и проверьте health:

```powershell
curl http://localhost:5104/api/health
```

Пример ответа без SMTP и OpenAI:

```json
{
  "status": "degraded",
  "metricsStorage": "ready",
  "rateLimitStorage": "ready",
  "emailConfigured": false,
  "aiConfigured": false,
  "fallbackAvailable": true
}
```

Это значит, что сервис работает, файловое хранилище готово, но email и OpenAI не настроены. Такой статус нормален для первого локального запуска.

Проверить метрики:

```powershell
curl http://localhost:5104/api/metrics
```

Проверить validation:

```powershell
curl -X POST http://localhost:5104/api/contact `
  -H "Content-Type: application/json" `
  -d '{ "name": "I", "phone": "bad", "email": "bad", "comment": "short" }'
```

Ожидаемый результат - `400` с ошибками по полям. Это хороший первый тест: он не требует SMTP и OpenAI.

Проверить успешную заявку можно после настройки SMTP:

```powershell
curl -X POST http://localhost:5104/api/contact `
  -H "Content-Type: application/json" `
  -d '{ "name": "Ivan Petrov", "phone": "+7 999 123-45-67", "email": "ivan@example.com", "comment": "Hello, I would like to discuss a backend project for my company." }'
```

Если SMTP настроен правильно, ответ будет `200`, а письмо придет на адрес из `Email:To`.

## Коды ответов

- `200`: заявка принята и email доставлен, либо health/metrics успешно возвращены.
- `400`: контактная заявка не прошла валидацию.
- `429`: контактная заявка отклонена rate limit.
- `500`: непредвиденная ошибка сервера или ошибка доставки email. Error responses безопасны и не раскрывают внутренние детали SMTP или провайдера.

## Интеграция AI

Интеграция OpenAI реализована в Infrastructure через `HttpClient`; Application layer зависит от `IAiAnalysisService`.

Prompt запрашивает компактный JSON со следующими полями:

- `classification`: `job_offer`, `project_request`, `question`, `spam` или `other`
- `sentiment`: `positive`, `neutral` или `negative`
- `draftResponse`: короткий профессиональный черновик ответа

Fallback используется, если OpenAI не настроен, отвечает слишком долго, возвращает quota/provider errors либо возвращает invalid JSON, отсутствующие поля или неизвестные enum-значения. Значения fallback:

- classification: `other`
- sentiment: `neutral`
- draft response: generic acknowledgement
- `usedAiFallback`: `true`

AI fallback не вызывает HTTP 500 и не блокирует доставку email. Ошибка доставки SMTP по-прежнему возвращает HTTP 500.

## Тесты

```powershell
dotnet test DeveloperLandingBackend.sln
```

Текущие тесты покрывают validation, rate limiting, порядок contact workflow, metrics, health, AI fallback и timing validation для contact workflow.

## AI-Assisted Work

AI assistance использовалась для черновой реализации и итераций по документации. Код был проверен локальными builds, tests, manual secret review и controller logic review. Секреты не передавались в процесс реализации и не были закоммичены.

# Star Wars Cards Catalog — Semester Work (11-507)

Учебный веб-проект на **C# (.NET)** без использования тяжёлых готовых фреймворков (вроде ASP.NET Core MVC или EF Core): собственный HTTP-сервер на базе `HttpListener`, маршрутизатор на рефлексии, шаблонизатор, сессионная авторизация через cookie, кастомная мини-ORM поверх `Npgsql` и база данных **PostgreSQL**.

## Архитектура проекта

- **HTTP-ядро и конфиг:** `HttpServer.cs`, `Router.cs`, `AppConfig.cs` (потокобезопасный Singleton на `Lazy<T>`), `SessionManager.cs`, `AuthContext.cs`, `Validator.cs`.
- **MVC:**
  - `Contollers/` (историческое имя папки в проекте) — обработчики страниц и авторизации (`HomeController`, `AuthController`, `AdminController`).
  - `Models/` — модели предметной области (`Card`, `User`).
  - `Views/` — HTML-шаблоны.
  - `TemplateEngine.cs` — подстановка свойств, списков, условий и экранирование HTML.
- **Слой данных:**
  - `Repositories/` — `ICardRepository`, `InMemoryCardRepository`, `PostgresCardRepository`.
  - `Data/MiniOrm.cs` — обёртка над `Npgsql` для чтения с маппингом и параметризованного выполнения команд.
- **Статика:** `static/` (стили, скрипты карточек, изображения в `static/images/`).
- **База данных:** `Database/schema.sql` и `Database/seed.sql`.

## Схема базы данных (`starwars_cards`)

В схеме используются 4 таблицы:

1. `races` — справочник рас (`id`, `name`, `code`).
2. `mechs` — справочник механизмов (`id`, `name`, `code`).
3. `cards` — карточки/жетоны (`id`, `name`, `description`, `image_url`, `unit_type`, `race_id`, `mech_id`, `attack_rating`, `move_rating`, `is_holo`, `created_at`).
   - Рейтинги `attack_rating` и `move_rating` ограничены диапазоном `0..5`.
   - Ограничение `chk_card_race_xor_mech` гарантирует, что для `entity` задан `race_id` (и `mech_id IS NULL`), а для `mech` — `mech_id` (и `race_id IS NULL`).
   - Внешние ключи на `races` и `mechs` настроены с `ON DELETE RESTRICT`.
4. `users` — учётные записи (`id`, `login`, `password_hash`, `role` — `User` / `Admin`, `created_at`).

## Запуск в Docker (рекомендуемый способ для переноса на другой ПК/ноутбук)

1. Убедитесь, что файлы `schema.sql` и `seed.sql` лежат в каталоге, который монтируется в `docker-compose` (например, `Database/schema.sql` и `Database/seed.sql`).
2. Проверьте, что в `AppConfig.cs` при наличии используются переменные окружения `APP_ADDRESS` и `APP_CONNECTION_STRING` (с fallback на `settings.json`).
3. Поднимите сервисы с чистого volume (скрипты из `/docker-entrypoint-initdb.d/` выполняются только при первой инициализации пустого каталога данных PostgreSQL):

   ```bash
   docker compose down -v
   docker compose up -d --build
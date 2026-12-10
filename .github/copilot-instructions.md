Інструкції для Copilot (проєкт Lab2_WebAPI)
Стек: ASP.NET Core Web API, .NET 8, EF Core + PostgreSQL (Npgsql).
Структура: Lab2Api (контролери, DTO, сервіси, мапінг), Lab2Api.Core (модель Entity), Lab2Api.Infrastructure (AppDbContext, міграції), Lab2Api.Tests (xUnit).
Бізнес-логіка живе в EntityService (інтерфейс IEntityService). Контролер лише викликає сервіс і мапить винятки на HTTP-коди: KeyNotFoundException -> 404, ArgumentException -> 400.
EntityService має два конструктори: без параметрів (in-memory список, для модульних тестів) і з AppDbContext (робота з БД). Нову логіку реалізуй так, щоб працювали обидва режими.
Для кожної нової функціональності додавай або оновлюй тести в Lab2Api.Tests (xUnit). Модульні тести: new EntityService(). Інтеграційні: SQLite in-memory (див. EntityUpdateIntegrationTests).
Публічні методи контролера документуй XML-коментарями (<summary>, <response code=...>) та атрибутами ProducesResponseType, як у Update і Delete.
Назва гілки: feature/<JIRA-KEY>-короткий-опис. Повідомлення комітів починай з ключа Jira.
У заголовку й описі Pull Request обов'язково вказуй ключ і посилання на User Story в Jira.
Не комітити .env, *.db, bin/, obj/.
Перед завершенням запускай dotnet build Lab2.sln і dotnet test Lab2.sln.
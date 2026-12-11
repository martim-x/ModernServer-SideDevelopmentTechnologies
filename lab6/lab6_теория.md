# ЛР6 — ORM, EF Core и внедрение зависимостей

В этой работе EF Core переводит LINQ-запросы к моделям в SQL и сохраняет изменения в SQL Server. Подход Code First: классы и конфигурация контекста задают таблицы и внешний ключ, а EnsureCreated создаёт схему при инициализации. Миграций в работе нет.

[Program.cs](ASPA/ASPA006_1/Program.cs): конфигурация Celebrities → IOptions<CelebritiesConfig> → фабрика Scoped-репозитория. [ApiEndpoints.cs](ASPA/ASPA006_1/ApiEndpoints.cs): POST получает Celebrity из JSON, а IRepository — из DI; проверяет поля и вызывает AddCelebrity. [Repository.cs](ASPA/DAL_Celebrity_MSSQL/Repository.cs): создаёт Entity, вызывает SaveChanges и переносит в модель ID, назначенный БД. [Context.cs](ASPA/DAL_Celebrity_MSSQL/Context.cs): настраивает SQL Server, таблицы и каскадное удаление событий.

Ошибка отсутствующей записи превращается в 404 Problem Details в [middleware](ASPA/ASPA006_1/ErrorHandlingMiddleware.cs). На [главной](ASPA/ASPA006_1/wwwroot/index.html) клик по фото вызывает GET /api/Lifeevents/Celebrities/{id} и показывает события.

Источники: [EF Core](https://learn.microsoft.com/en-us/ef/core/), [пулы подключений и контекстов](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics), [Options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options). [Вопросы и ответы](lab6_вопросы_ответы.md).

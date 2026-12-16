# Лабораторная работа №6 — ASP.NET Core API и SQL Server DAL

**Условие:** [методичка ЛР6](../labs/Лабораторная_06_ASPNETCORE_API/Лабораторная_06_ASPNETCORE_API.pdf).

**Решение:** `lab6/ASPA/ASPA.sln` · **Платформа:** .NET 10 · **Основной проект:** `ASPA006_1`.

Работа продолжает проект `lab4`: вместо JSON-репозитория используется Entity Framework Core и Microsoft SQL Server. Репозиторий реализует контракт из приложенного задания, API разделено на группы `/api/Celebrities` и `/api/Lifeevents`, а HTML-страница показывает знаменитостей и их события.

## Проекты

| Проект | Роль |
|---|---|
| `DAL_Celebrity` | POCO-модели и generic-интерфейсы DAL; сохраняет написание `GetLifeevetById` из задания |
| `DAL_Celebrity_MSSQL` | EF Core `Context`, SQL Server `Repository` и безопасно неразрушающий по умолчанию `Init` |
| `DAL_Celebrity_MSSQL_Test` | Консольный smoke-сценарий всех операций DAL; требует `CELEBRITIES_CONNECTIONSTRING` |
| `ASPA006_1` | Minimal API, middleware ошибок, конфигурация `IOptions<CelebritiesConfig>`, `wwwroot/index.html` |

## Сборка и запуск

Из корня репозитория:

```bash
dotnet restore lab6/ASPA/ASPA.sln
dotnet build lab6/ASPA/ASPA.sln
```

Перед первым API-запросом задайте `Celebrities:ConnectionString` в `lab6/ASPA/ASPA006_1/Celebrities.config.json` или переменную окружения `Celebrities__ConnectionString`. Не сохраняйте реальные пароли в git. Запускайте с корня проекта, чтобы `Photos/` находилась по ожидаемому пути:

```bash
cd lab6/ASPA/ASPA006_1
dotnet run
```

По умолчанию адрес `http://localhost:5204`; корень `/` отдаёт `wwwroot/index.html`. Условие SQL Server не заменено SQLite или mock-хранилищем: для выполнения API нужен реальный SQL Server и существующая база с таблицами `Celebrities` и `Lifeevents`.

## Инициализация и smoke-проверка DAL

`Init.Execute()` создаёт схему и добавляет 10 знаменитостей/20 событий, только если таблица `Celebrities` пуста. Удаление базы не включено по умолчанию. `Execute(delete: true)` разрушителен и допускается только для выделенной одноразовой БД.

Для проверки операций на изолированной тестовой БД:

```bash
export CELEBRITIES_CONNECTIONSTRING='Server=localhost;Database=LES_LAB6_TEST;User Id=...;Password=...;TrustServerCertificate=True'
dotnet run --project lab6/ASPA/DAL_Celebrity_MSSQL_Test/DAL_Celebrity_MSSQL_Test.csproj
```

Smoke-приложение проверяет чтение, добавление, обновление и удаление обеих сущностей, поиск по имени, события по знаменитости и знаменитость по событию. Не направляйте тест на общую/учебную базу: он создаёт, изменяет и удаляет записи.

## API

### Celebrities

- `GET /api/Celebrities/` — все записи.
- `GET /api/Celebrities/{id}` — по ID.
- `GET /api/Celebrities/Lifeevents/{id}` — знаменитость по ID события.
- `POST /api/Celebrities/`, `PUT /api/Celebrities/{id}`, `DELETE /api/Celebrities/{id}`.
- `GET /api/Celebrities/photo/{fname}` — файл из настроенной папки `Photos`; путь ограничен одним именем файла.

### Lifeevents

- `GET /api/Lifeevents/`, `GET /api/Lifeevents/{id}`.
- `GET /api/Lifeevents/Celebrities/{id}` — события знаменитости.
- `POST /api/Lifeevents/`, `PUT /api/Lifeevents/{id}`, `DELETE /api/Lifeevents/{id}`.

Маршруты с ID требуют положительное целое число (`{id:int:min(1)}`). Для отсутствующей записи middleware отдаёт Problem Details с 404; например, удаление несуществующего события использует `detail: "#404004:Lifeevent Id = 10"` и `instance: "ANC25"`. Некорректное тело/значения получают 400; непредвиденная серверная ошибка — 500 без раскрытия внутреннего текста исключения.

Запросы из п. 17 — в [app.http](ASPA/ASPA006_1/app.http). Запускайте их на тестовой БД: DELETE по фиксированным ID удаляет исходные записи. Для PUT и создания события HTTP-клиент берёт ID из ответов именованных POST-запросов (`createCelebrity` и `createLifeevent`), а не номера со скриншотов. Сначала выполните соответствующие POST.

## Набор данных и изображения

Seed согласован с образцом задания: celebrity ID 1–10, а события добавляются парами по каждой знаменитости. Поэтому, в частности, событие `id=7` связано с Donald Knuth, `id=10` — с Linus Torvalds. Фото из задания и предыдущей лабораторной скопированы в `ASPA006_1/Photos/` (файлы: Berners-Lee.jpg, Chomsky.jpg, Codd.jpg, Dijkstra.jpg, Knuth.jpg, Linus.jpg, Neumann.jpg). Для Ada Lovelace, Charles Babbage и Andrew Tanenbaum исходных фото в локальных материалах нет; API сообщает 404, а Index.html показывает нейтральную заглушку, не выдумывая портреты.

## Сверка с методичкой и фактический прогон

| Пункты | Что проверено |
|---|---|
| 1–4 | LES: `Celebrities` и `Lifeevents` связаны по `Lifeevents.CelebrityId`; EF Core использует SQL Server. Методы DAL соответствуют приложенному интерфейсу, включая `GetLifeevetById`. `Init` создал 10 знаменитостей и 20 событий. |
| 5–8 | Консольный тест на отдельной БД: чтение, добавление, изменение, поиск, обе связки сущностей и удаление. `PASS` печатается только после проверки, что удалённых записей больше нет. |
| 9–14 | `ASPA006_1`, ссылка на DAL, `Celebrities.config.json`, `IOptions<CelebritiesConfig>` и Scoped-репозиторий. Источник фото — локальный комплект материалов; подключение к DiskStation не проверялось. |
| 15–17 | Проверены обе группы маршрутов, CRUD, связь по ID и JPEG. Неподходящий ID → 404; повторный DELETE → 404 Problem Details с `#404002` или `#404004` и `instance: "ANC25"`. `nationality: null` и некорректный JSON → 400. |
| 18–19 | `/` → 200 и галерея из 10 элементов. В Chrome один клик по Noam Chomsky показал две строки с именем, датой и описанием под галереей; клик по Tim Berners-Lee обновил строки. |

Сборка: **0 ошибок, 0 предупреждений**. DAL и HTTP проверены на одноразовом локальном Microsoft SQL Server 2022. Учебная база не использовалась.

## Вопросы и ответы к защите

### 1. Что такое ORM?

**ORM (Object-Relational Mapping)** связывает объекты программы с реляционной БД. Класс соответствует типу записей, экземпляр – строке, свойства – столбцам, связи – внешним ключам. В [Celebrity.cs](ASPA/DAL_Celebrity/Celebrity.cs) свойство `Lifeevent.CelebrityId` указывает, к какой знаменитости относится событие. ORM формирует SQL, но сами данные остаются в SQL Server.

### 2. Какие существуют подходы для работы с ORM?

Различие в том, **что считают исходным описанием данных**.
- **Code First:** сначала классы и правила отображения, затем по ним создают схему или формируют миграции.
- **Database First:** сначала готовая БД, из неё можно сгенерировать классы и контекст (scaffolding).
- **Model First:** сначала визуальная модель, из которой получают код и схему. Это классический подход EF с EDMX, а не стандартный рабочий процесс EF Core.

### 3. Какой подход используется в лабораторной и как это видно по коду?

**Code First.** В [Context.cs](ASPA/DAL_Celebrity_MSSQL/Context.cs) метод `OnModelCreating` описывает таблицы, ключи, длину строк и связь один ко многим. `HasForeignKey(item => item.CelebrityId)` задаёт внешний ключ, `DeleteBehavior.Cascade` – удаление связанных событий при удалении знаменитости. В [Init.cs](ASPA/DAL_Celebrity_MSSQL/Init.cs) при включённом создании вызывается `EnsureCreated()`. Это не миграция: существующую схему метод не обновит. `EnsureDeleted()` при включённом удалении уничтожает базу, а не просто очищает список в памяти.

### 4. Что такое DTO, Value Object, POCO и Entity?

Эти термины отвечают на разные вопросы: **зачем объект передают, как сравнивают и от какой инфраструктуры он зависит**.
- **DTO** переносит данные через границу, например тело запроса создания с именем и страной, без серверного Id.
- **Value Object** определяется значениями, а не идентификатором. Учебный пример: два объекта кода страны `BY` равны по значению.
- **POCO** – обычный класс .NET без обязательного наследования от класса ORM.
- **Entity** имеет идентичность: у двух людей могут совпасть имена, но разные `Id` означают разные записи.
В ЛР6 `Celebrity` одновременно POCO и Entity. В POST принимается сама `Celebrity`, отдельного класса DTO или объекта-значения для страны в этом CRUD нет.

### 5. Что такое Entity Framework и как он работает?

**Entity Framework Core** – ORM Microsoft. Здесь `Context` наследует `DbContext`, `UseSqlServer` выбирает провайдер, `DbSet<Celebrity>` представляет набор сущностей. Провайдер переводит поддерживаемые LINQ-выражения в SQL. В [Repository.cs](ASPA/DAL_Celebrity_MSSQL/Repository.cs) для чтения `GetCelebrityById` использует `AsNoTracking()` и `FirstOrDefault`: результат не отслеживается для последующей записи. При добавлении `Add` отмечает новую сущность, а `SaveChanges()` выполняет запись в БД.

### 6. Что такое пул соединений?

**Пул соединений** – запас открытых физических соединений с БД, которыми управляет драйвер. При `Open()` драйвер может выдать свободное соединение подходящего пула; при `Close()` или `Dispose()` обычно возвращает его в пул. Так не приходится заново устанавливать соединение при каждом обращении. Новый `DbContext` для следующего запроса не обязательно означает новое физическое подключение. Пул контекстов EF – отдельный механизм.

### 7. Что такое Dependency Injection?

**DI – внедрение зависимостей:** объект получает нужные ему сервисы извне. В [Program.cs, строки 9–16](ASPA/ASPA006_1/Program.cs#L9-L16) регистрируется фабрика `AddScoped<IRepository>`. Она читает настройки и вызывает `Repository.Create`. В [ApiEndpoints.cs, строки 9–12](ASPA/ASPA006_1/ApiEndpoints.cs#L9-L12) `id` приходит из URL, а `IRepository repo` – из DI-контейнера, не из JSON клиента.

### 8. Какие есть варианты жизненного цикла сервисов?

- **Transient** (`AddTransient`) – новый экземпляр при каждом получении сервиса.
- **Scoped** (`AddScoped`) – один экземпляр на область, обычно на HTTP-запрос. Два обращения к `IRepository` в одной области вернут один репозиторий, а следующий запрос получит другой.
- **Singleton** (`AddSingleton`) – один экземпляр на корневой контейнер; его могут одновременно использовать разные запросы.
В ЛР6 репозиторий сам создаёт `Context`. Регистрировать такой репозиторий как singleton нельзя без изменения архитектуры: один изменяемый `DbContext` не предназначен для параллельной работы разных запросов.

### 9. Что такое Dependency Inversion и чем он отличается от DI?

**DIP – принцип инверсии зависимостей:** прикладная логика не должна зависеть от деталей хранения; обе стороны опираются на контракт. **DI – способ передать исполнителя** этого контракта. У нас обработчик вызывает `repo.GetCelebrityById(id)`, не создавая SQL-запрос. Нюанс: конкретный `IRepository` в [DAL_Celebrity_MSSQL](ASPA/DAL_Celebrity_MSSQL/IRepository.cs) расширяет общий `DAL_Celebrity.IRepository<Celebrity, Lifeevent>`. Поэтому код обращается к интерфейсу, но ссылка на SQL-проект у приложения остаётся.

### 10. Что такое интерфейс IOptions и как он применяется в ЛР6?

**`IOptions<T>` даёт типизированные настройки через `.Value`.** В `Program.cs` читается `Celebrities.config.json`, затем переменные окружения. `Configure<CelebritiesConfig>` связывает секцию `Celebrities` со свойствами класса. Фабрика репозитория берёт `ConnectionString`, раздача фото использует `PhotosFolder` и `PhotosRequestPath`. Обычный `IOptions<T>` не перечитывает значение при каждом запросе. Для обновлений есть `IOptionsSnapshot<T>` на область и `IOptionsMonitor<T>` с текущим значением и уведомлениями.

### Как проследить один запрос в коде

`GET /api/Celebrities/1` → `MapCelebrityApi` выбирает `/{id:int:min(1)}` → DI предоставляет `IRepository` → `GetCelebrityById(1)` выполняет запрос через EF Core → при наличии записи возвращается JSON. Если записи нет, обработчик выбрасывает исключение через `Missing`, а [ErrorHandlingMiddleware](ASPA/ASPA006_1/ErrorHandlingMiddleware.cs) формирует ответ с кодом 404. При завершении области запроса контейнер освобождает репозиторий.

Справка: [Создание схемы в EF Core](https://learn.microsoft.com/en-us/ef/core/managing-schemas/ensure-created).

### Дополнительные материалы

- [Теория и разбор кода](lab6_теория.md)
- [Вопросы и ответы](lab6_вопросы_ответы.md)

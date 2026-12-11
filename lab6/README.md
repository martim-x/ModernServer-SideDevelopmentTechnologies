# Лабораторная работа №6 — ASP.NET Core API и SQL Server DAL

**Условие:** [методичка ЛР6](../labs/Лабораторная_06_ASPNETCORE_API/Лабораторная_06_ASPNETCORE_API.pdf).

**Решение:** `lab6/ASPA/ASPA.sln` · **Платформа:** .NET 8 · **Основной проект:** `ASPA006_1`.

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

## К защите

- [Теория и разбор кода](lab6_теория.md)
- [Вопросы и ответы](lab6_вопросы_ответы.md)

# Лабораторная работа №8 — ASP.NET Core MVC

**Решение:** `lab8/ASPA/ASPA.sln` · **Проект:** `ASPA008_1` · **Платформа:** .NET 10.

MVC приложение продолжает DAL из лабораторной №6: контроллер `CelebritiesController` использует generic-контракт `IRepository<Celebrity, Lifeevent>`, Razor Views формируют UI, action-фильтр добавляет данные Wikipedia/Facebook в `HttpContext.Items`, а HTML helper генерирует изображения с локальных файлов.

## Сборка

```bash
dotnet restore lab8/ASPA/ASPA.sln
dotnet build lab8/ASPA/ASPA.sln
```

Для запуска нужны SQL Server, созданная база LES и параметр подключения. Реальный пароль не хранится в конфигурации:

```bash
export Celebrities__ConnectionString='Server=localhost;Database=LES28X;User Id=...;Password=...;TrustServerCertificate=True'
cd lab8/ASPA/ASPA008_1
dotnet run
```

Адрес разработки: `http://localhost:5208`. Пути фото и ISO JSON задаются в `Celebrities.config.json`; значения можно переопределить через `Celebrities__PhotosFolder`, `Celebrities__PhotosRequestPath`, `Celebrities__ISO3166Alpha2Path`.

## Функциональность

- `GET /` — галерея.
- `GET /{id}` — карточка знаменитости; фильтр делает best-effort запрос Wikipedia OpenSearch и помещает результат в `HttpContext.Items["WIKI"]`; Facebook пока представлен учебным placeholder.
- `GET /0` — форма добавления с JPEG, затем экран подтверждения; файл и запись сохраняются только после подтверждения.
- Редактирование и удаление доступны из карточки; удаление требует отдельного POST-подтверждения.
- `GET /Celebrities/AllLifeEvents` — все события; `GET /Celebrities/LifeEvents/{id}` — события выбранной знаменитости.
- Фото отдаются из `Photos` под `PhotosRequestPath`. HTML helper использует `wwwroot/images/no-photo.svg`, если локальной фотографии нет.
- Коды стран ISO 3166-1 alpha-2 берутся из приложенного JSON.

## Сверка с методичкой

| Пункт | Результат |
|---|---|
| 1–2 | Решение ASPA и проект ASPA008_1 на .NET 10; DAL из ЛР6 и библиотека ANC25_WEBAPI_DLL содержат требуемые сервисы, обработчик ошибок и API без дублирования исходника ЛР6. |
| 3–4 | В Program.cs подключены конфигурация, сервисы, middleware, API и три маршрута MVC. Celebrities.config.json содержит настройки SQL, фото и ISO-кодов. |
| 5 | По `/` доступна галерея с навигацией Home / Life Events и общим Layout. |
| 6 | Форма принимает JPEG; предпросмотр не сохраняет черновик в SQL или Photos. Подтверждение сохраняет файл и строку, отмена не сохраняет. |
| 7–8 | Карточка открывается по ID; action-фильтр до вызова action получает ссылки Wikipedia и передаёт их через HttpContext.Items. Facebook — строка-заглушка, как в примере. |
| 9–10 | Редактирование и экран подтверждения удаления перед отдельным POST. |
| 11–12 | `Html.CelebrityPhotoTag` для фото; общий `_Layout.cshtml`. |
| 13 | `_NewCelebrityForm.cshtml` — partial с `Html.BeginForm`, `Html.DropDownList` и `@inject CountryCodes`. |
| 14 | Сквозной прогон SQL/HTTP пройден; см. ниже. |

## Проверка

Чистая сборка: 0 ошибок, 0 предупреждений. На отдельном локальном Microsoft SQL Server 2022 проверены галерея, карточка, выдача изображения, общий и персональный списки событий, предварительный просмотр и отмена без записи, создание после подтверждения, редактирование и POST-удаление. После удаления карточка отвечает 404. При открытии карточки Noam Chomsky action-фильтр получил ссылки из Wikipedia. Дополнительно: JPEG дошёл до конечного файла без изменения байтов, неверный формат отклонён, повтор подтверждения даёт 400; все три группы API доступны в MVC-приложении, для отсутствующей записи ответ содержит `ANC28`. Учебная база не использовалась.

## Вопросы и ответы к защите

### 1. Что такое MVC?

**Model–View–Controller** разделяет ответственность. Модель представляет данные и правила, контроллер обрабатывает запрос и выбирает результат, представление формирует интерфейс. В ЛР8 `CelebritiesController.Human` получает человека и события из репозитория, собирает `CelebrityDetailsViewModel` и передаёт её в `Human.cshtml`. Представление не делает запрос в БД.

### 2. Что такое Web API, чем он отличается от MVC и как в нём происходит маршрутизация?

**Web API** – HTTP-интерфейс для программных клиентов. Вместо готовой страницы он обычно возвращает данные, например JSON, и статус. MVC – архитектурный подход, поэтому эти понятия не исключают друг друга. Для API на контроллерах часто используют `ControllerBase`, `[ApiController]`, `[Route("api/[controller]")]`, `[HttpGet("{id:int}")]` и `MapControllers()`.
В ЛР8 API реализован иначе: `app.MapCelebrityApi()` подключает [Minimal API из ЛР6](../lab6/ASPA/ASPA006_1/ApiEndpoints.cs) через [проект библиотеки](ASPA/ANC25_WEBAPI_DLL/ANC25_WEBAPI_DLL.csproj). Сравнение для защиты: `GET /api/Celebrities/1` возвращает данные, а `GET /1` открывает HTML-карточку через MVC, если запись существует.

### 3. Как происходит маршрутизация в MVC-приложении?

**Маршрутизация выбирает конкретное действие контроллера.** Из шаблона и значений по умолчанию получаются `controller`, `action` и параметры, учитываются ограничения и HTTP-метод. Для `/1` выбирается `CelebritiesController.Human`, а при привязке параметров строка `1` преобразуется в `int id`. Только после выполнения действия станет известно, будет ли результатом HTML, перенаправление или ошибка.

### 4. Какие есть способы задания маршрутов в MVC?

**По соглашению** общий шаблон задают через `MapControllerRoute`. **По атрибутам** шаблон пишут на классе или методе, например `[Route("people")]` и `[HttpGet("{id:int}")]`. У нас маршруты страниц заданы по соглашению, а `[HttpPost]` без шаблона у `Create` ограничивает метод запроса, но сам по себе не задаёт новый путь.

### 5. Как в коде создаются шаблоны маршрутов?

В [Program.cs, строки 28–30](ASPA/ASPA008_1/Program.cs#L28-L30) `name` именует маршрут, `pattern` описывает путь, `defaults` подставляет недостающие значения. Специальные маршруты зарегистрированы раньше общего.

| Шаблон | Пример | Что выбрано |
|---|---|---|
| `0` | `/0` | `Celebrities.NewHumanForm()` – форма создания |
| `{id:int:min(1)}` | `/5` | `Celebrities.Human(5)` – карточка |
| `{controller=Celebrities}/{action=Index}/{id?}` | `/` или `/Celebrities/Index` | `Celebrities.Index()` – галерея |

У `0` и `5` разный смысл: ограничение `min(1)` исключает ноль из маршрута карточки.

### 6. Как контроллер понимает, какое представление вызвать?

**Действие возвращает `ViewResult`, а файл ищет движок представлений.** В [CelebritiesController.cs](ASPA/ASPA008_1/Controllers/CelebritiesController.cs) вызов `View(model)` из `Human` использует имя действия. Сначала ищется `Views/Celebrities/Human.cshtml`, затем `Views/Shared/Human.cshtml`. В `Create` имя задано явно: `View("NewHumanForm", model)` повторно показывает форму, `View("ConfirmCreate", preview)` показывает подтверждение. `View` не отправляет браузер на другой URL, а `RedirectToAction` инициирует новый запрос.

### 7. Как передать данные из контроллера в представление? Какие объекты используются?

- **`View(model)`** – основной способ передать типизированную модель. В [Human.cshtml](ASPA/ASPA008_1/Views/Celebrities/Human.cshtml) объявлено `@model CelebrityDetailsViewModel`.
- **`ViewData`** – словарь. Контроллер записывает `ViewData["Title"] = celebrity.FullName`.
- **`ViewBag`** – динамический доступ к тому же словарю: `ViewBag.Title` соответствует `ViewData["Title"]`.
- **`TempData`** сохраняет небольшое значение до чтения, в том числе через перенаправление. `Peek` и `Keep` позволяют его сохранить.
В этой работе фильтр передаёт данные действию через `HttpContext.Items` в пределах одного запроса. Уже действие кладёт их в модель представления.

### 8. Как происходит привязка модели в представлении?

**Вывод данных и разбор запроса – два направления.** При показе формы `View(model)` передаёт объект, а `@model CelebrityFormViewModel` задаёт тип `Model`. В `<input asp-for="FullName">` Tag Helper формирует имя поля и значение. Когда браузер отправляет POST, механизм model binding заполняет `CelebrityFormViewModel model` по именам полей и связывает файл с `IFormFile? upload`. Ошибки доступны в `ModelState`. При повторном показе формы введённое значение из `ModelState` может иметь приоритет над значением свойства.

### 9. Какие есть виды фильтров в MVC? Как создать фильтр до и после действия?

**Фильтры авторизации** проверяют доступ; **ресурсные** охватывают обработку начиная до привязки модели; **фильтры действий** окружают вызов метода; **фильтры исключений** обрабатывают часть необработанных ошибок MVC; **фильтры результата** окружают выполнение результата, например рендеринг Razor.
Синхронно реализуют `IActionFilter` с `OnActionExecuting` и `OnActionExecuted`. Асинхронно реализуют `IAsyncActionFilter` с одним методом `OnActionExecutionAsync`. Схема внутри метода:

```csharp
// До действия: доступны context.ActionArguments.
var executed = await next();
// После действия: доступен executed.Result. HTML ещё не отрисован.
```

Применение: атрибут на методе или классе, глобально через `options.Filters`, с DI через `ServiceFilter` или `TypeFilter`. В [InfoOfCelebrityAsyncActionFilter.cs](ASPA/ASPA008_1/Filters/InfoOfCelebrityAsyncActionFilter.cs) перед `Human` читается `id`, ссылки записываются в `HttpContext.Items`, затем вызывается `await next()`. Собственного кода после `next` в этом фильтре нет.

### 10. Как проходит жизненный цикл MVC-приложения?

**При старте** `AddControllersWithViews` регистрирует сервисы, `Build` создаёт приложение, затем подключаются middleware и маршруты, `Run` запускает обработку запросов. Успешный запрос к карточке проходит так:

```text
GET /1 → middleware → маршрутизация → авторизация → MVC
  → фильтры авторизации → ресурсные фильтры (до)
  → создание контроллера через DI → привязка id и валидация
  → фильтры действия (до) → Human(1) → фильтры действия (после)
  → фильтры результата (до) → выполнение ViewResult, Razor → HTML
  → фильтры результата (после) → ресурсные фильтры (после) → ответ
```

Фильтры исключений не являются обязательным шагом успешного запроса и не перехватывают ошибку рендеринга `ViewResult`. По завершении запроса освобождаются scoped-сервисы; сервер продолжает принимать запросы до остановки хоста.

### 11. Что такое HTML Helpers?

**HTML Helpers** – методы объекта `Html` в Razor, которые помогают формировать HTML. Например, `Html.BeginForm` создаёт форму, а при выходе из `using` закрывает её. В [форме создания](ASPA/ASPA008_1/Views/Celebrities/_NewCelebrityForm.cshtml) целевое действие – `Create`, метод – POST, кодировка `multipart/form-data` нужна для файла.

### 12. Какие есть виды хелперов? Приведите примеры.

- **Обычные:** `Html.TextBox("FullName")`, `Html.DropDownList("Nationality", ...)` – поле выбирают по имени.
- **Строго типизированные:** `Html.TextBoxFor(m => m.FullName)` – свойство проверяет компилятор.
- **Шаблонные:** `Html.DisplayFor(m => m.FullName)` и `Html.EditorFor(m => m.FullName)` используют шаблон отображения или редактирования.
- **Пользовательские:** [CelebrityPhotoTag](ASPA/ASPA008_1/Helpers/CelebrityPhoto.cs) – метод расширения `IHtmlHelper`, возвращающий `IHtmlContent`. В карточке вызывается через `@Html.CelebrityPhotoTag(...)`.
`<input asp-for="FullName">` – уже **Tag Helper**: логика подключается через атрибут HTML, а не через вызов `Html`.

### 13. Что такое частичное представление?

**Partial view** – фрагмент `.cshtml`, который родительское представление встраивает в свой HTML. В [NewHumanForm.cshtml](ASPA/ASPA008_1/Views/Celebrities/NewHumanForm.cshtml) строка `<partial name="_NewCelebrityForm" model="Model" />` передаёт текущую модель форме. Новый HTTP-запрос не нужен. В отличие от partial, общий `_Layout.cshtml` окружает основное содержимое и вызывает `RenderBody()`.

### 14. Для чего нужна директива @inject?

**`@inject Тип Имя`** даёт представлению свойство, значение которого разрешается через DI. В [регистрации сервисов](ASPA/ANC25_WEBAPI_DLL/CelebritiesServiceCollectionExtensions.cs#L28) есть `AddSingleton<CountryCodes>()`. В форме `@inject CountryCodes Countries` предоставляет этот справочник, а `Countries.AsSelectList(Model.Nationality)` готовит варианты для `Html.DropDownList`. `@model` приносит данные конкретной формы, `@inject` – сервис для работы с ними.

Справка: [Фильтры MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-8.0).

### Дополнительные материалы

- [Теория и разбор кода](lab8_теория.md)
- [Вопросы и ответы](lab8_вопросы_ответы.md)

# Лабораторная работа №8 — ASP.NET Core MVC

**Решение:** `lab8/ASPA/ASPA.sln` · **Проект:** `ASPA008_1` · **Платформа:** .NET 8.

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
| 1–2 | Решение ASPA и проект ASPA008_1 на .NET 8; DAL из ЛР6 и библиотека ANC25_WEBAPI_DLL содержат требуемые сервисы, обработчик ошибок и API без дублирования исходника ЛР6. |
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

## К защите

- [Теория и разбор кода](lab8_теория.md)
- [Вопросы и ответы](lab8_вопросы_ответы.md)

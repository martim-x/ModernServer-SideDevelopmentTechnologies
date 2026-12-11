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
- `GET /0` — форма добавления, затем экран подтверждения; запись сохраняется только при подтверждении.
- Редактирование и удаление доступны из карточки; удаление требует отдельного POST-подтверждения.
- `GET /Celebrities/AllLifeEvents` — все события; `GET /Celebrities/LifeEvents/{id}` — события выбранной знаменитости.
- Фото отдаются из `Photos` под `PhotosRequestPath`. HTML helper использует `wwwroot/images/no-photo.svg`, если локальной фотографии нет.
- Коды стран ISO 3166-1 alpha-2 берутся из приложенного JSON.

## Проверка

На текущем этапе build собран с DAL №6; HTTP/SQL демонстрация не выполнялась. Подключение к реальному SQL Server, Wikipedia и обработка форм должны проверяться в окружении с настроенной базой и сетью. Проект не содержит пароля к учебной базе.

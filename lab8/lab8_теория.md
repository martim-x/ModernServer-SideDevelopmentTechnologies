# ЛР8 — ASP.NET Core MVC

Model представляет данные и правила, View отображает данные, Controller обрабатывает запрос и выбирает результат. В отличие от ориентированной на HTML ЛР8, ЛР6 — Web API с JSON и HTTP-статусами, реализованное через Minimal API.

[Program.cs](ASPA/ASPA008_1/Program.cs): AddControllersWithViews регистрирует MVC; MapControllerRoute задаёт маршруты. / → Celebrities/Index; /0 → NewHumanForm; /1 → Human(id: 1). [CelebritiesController](ASPA/ASPA008_1/Controllers/CelebritiesController.cs) получает репозиторий и передаёт модели в View. При вызове Human [action-фильтр](ASPA/ASPA008_1/Filters/InfoOfCelebrityAsyncActionFilter.cs) читает id, подготавливает справочные данные в HttpContext.Items и вызывает next. После next в этом фильтре кода нет; Facebook — заглушка.

```text
HTTP → выбор action → authorization → resource до → привязка модели
     → action filter до → action → action filter после
     → result filter до → выполнение результата → result filter после
     → resource после → ответ
```

[_Layout.cshtml](ASPA/ASPA008_1/Views/Shared/_Layout.cshtml) оборачивает экран общей разметкой; [CelebrityPhotoTag](ASPA/ASPA008_1/Helpers/CelebrityPhoto.cs) формирует тег фото. [Частичное представление формы](ASPA/ASPA008_1/Views/Celebrities/_NewCelebrityForm.cshtml) получает список стран через @inject и строит multipart-форму через Html.BeginForm. Create показывает JPEG из временного черновика, ConfirmCreate сохраняет JPEG и строку в SQL Server. [Вопросы и ответы](lab8_вопросы_ответы.md).

Источники: [маршрутизация MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing?view=aspnetcore-8.0), [фильтры MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-8.0).

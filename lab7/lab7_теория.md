# ЛР7 — Razor Pages

Razor Pages организует логику вокруг страницы: URL → страница → handler. Связка Razor-шаблона и PageModel заменяет отдельный контроллер для каждой страницы. PageModel получает зависимости, обрабатывает запрос и передаёт данные шаблону через публичные свойства.

```text
HTTP → маршрутизация → выбор Page и handler → привязка + ModelState
     → OnGet / OnPost / именованный handler → Razor HTML или redirect
```

[Program.cs](ASPA/ASPA007_1/Program.cs): AddRazorPages регистрирует сервисы; MapRazorPages регистрирует endpoints. [IndexModel](ASPA/ASPA007_1/Pages/Index.cshtml.cs) читает список; [Photo.cshtml](ASPA/ASPA007_1/Pages/Photo.cshtml) объявляет параметр id через @page.

[NewModel](ASPA/ASPA007_1/Pages/New.cshtml.cs): первый POST проверяет поля и файл, кладёт черновик в память под токеном и показывает предпросмотр. Именованный OnPostConfirmAsync читает и аннулирует токен, сохраняет фото и запись, затем перенаправляет на Index. Предпросмотр сам не добавляет запись.

Источник: [Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-8.0). [Вопросы и ответы](lab7_вопросы_ответы.md).

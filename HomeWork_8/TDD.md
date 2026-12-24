# Экранирование знака доллара

Проверка находится в [HtmlTemplateRendererTests](MiniHttpServer/MiniHttpServer.HtmlTemplating.UnitTests/Renderers/HtmlTemplateRendererTests.cs). Пример позволяет вывести на странице буквальную запись переменной шаблона.

1. **Red.** В тесте `RenderFromString_EscapedDollar_KeepsLiteralPlaceholder` модель содержит имя Alex. Для `$${Name}` ожидалось `${Name}`, но первоначальная реализация возвращала `$Alex`.
2. **Green.** В список директив добавлен `$$`. Парсер потребляет оба знака и создаёт текстовый узел с одним знаком доллара.
3. **Refactor.** Для экранированного символа используется тот же `Literal`, что и для обычного текста. Рендерер не обрабатывает результат подстановки повторно. Это отдельно проверяет `RenderFromString_DirectiveInData_DoesNotReparseValue`.

Проверка из корня репозитория

```powershell
dotnet test HomeWork_8/MiniHttpServer --filter "FullyQualifiedName~EscapedDollar"
dotnet test HomeWork_8/MiniHttpServer
```

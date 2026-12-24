# MiniHttpServer.ORM

Самостоятельная библиотека .NET 8 для параметризованных CRUD-операций. Её можно использовать в консольном приложении, службе или веб-проекте. Зависимостей от HTTP-фреймворка и пакетов конкретной СУБД нет.

## Подключение

Добавьте ссылку на `MiniHttpServer.ORM.csproj` в свой проект и установите в **приложение** драйвер выбранной базы. Для сборки локального NuGet-пакета из каталога библиотеки выполните `dotnet pack -c Release`.

В следующем примере приложение передаёт фабрику драйвера и строку подключения. Таблица `Books` уже существует, столбец `Id` заполняет СУБД.

```csharp
using System.Data.Common;
using MiniHttpServer.ORM;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
}

public static class Catalog
{
    public static async Task<IReadOnlyList<Book>> LoadAsync(
        DbProviderFactory factory, string connectionString, CancellationToken token)
    {
        IOrmContext orm = new OrmContext(factory, connectionString);
        return await orm.GetAllAsync<Book>("Books", token);
    }
}
```

В качестве фабрики подойдут, например, `SqliteFactory.Instance` и `NpgsqlFactory.Instance`. Можно передать и функцию, которая создаёт новое закрытое соединение, например `new OrmContext(() => new SqliteConnection(connectionString))`. Каждая операция открывает и освобождает своё соединение. Для базы SQLite в памяти используйте общий кеш и держите отдельное соединение открытым до завершения работы.

## Запись и ключи

```csharp
await orm.InsertAsync("Books", new Book { Title = "Мастер и Маргарита" });
var book = await orm.GetByIdAsync<Book>("Books", id);
if (book != null)
{
    book.Title = "Новое название";
    int updated = await orm.UpdateAsync("Books", id, book);
    int deleted = await orm.DeleteAsync("Books", id);
}
```

Методы записи возвращают количество затронутых строк. Для записей со своим ключом, например строкой `Code`, создайте контекст с параметрами `keyColumn: "Code", generatedKey: false`. Тогда INSERT включает ключ, а UPDATE по-прежнему оставляет его неизменным. Для каждой таблицы с другим соглашением о ключе создайте свой контекст.

## Диалекты и ограничения

- По умолчанию имена заключаются в двойные кавычки, параметры обозначаются `@p0`, `@p1` и так далее. Чтобы изменить эти правила, передайте подкласс `SqlDialect`. Переопределите `QuoteIdentifier`, `ParameterName` и при необходимости `Placeholder`. Для позиционных параметров `Placeholder` может возвращать `?`.
- Имена таблиц и столбцов состоят из латинских букв, цифр и подчёркиваний. Первый символ не может быть цифрой. Допускается запись `schema.Table`. Передавайте имена таблиц из кода приложения. Значения всегда передаются как параметры.
- При чтении требуются публичный конструктор без параметров и публичные свойства с сеттерами. При записи используются публичные читаемые свойства. Имена свойств должны соответствовать столбцам, включая регистр при использовании регистрозависимых идентификаторов.
- Поддерживаются простые скалярные свойства и один ключ. Создание схемы, связи, составные ключи и отслеживание изменений остаются задачей приложения.

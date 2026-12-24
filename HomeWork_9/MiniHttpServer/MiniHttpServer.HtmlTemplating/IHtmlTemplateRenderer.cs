namespace MiniHttpServer.HtmlTemplating;

/// <summary>Формирует HTML из шаблона и данных модели.</summary>
public interface IHtmlTemplateRenderer
{
    /// <summary>Подставляет свойства, вычисляет условия и разворачивает циклы.</summary>
    /// <param name="htmlTemplate">Исходная разметка с директивами.</param>
    /// <param name="dataModel">Модель с публичными свойствами.</param>
    /// <returns>Разметка с HTML-кодированными значениями.</returns>
    string RenderFromString(string htmlTemplate, object dataModel);

    /// <summary>Загружает шаблон и выполняет подстановку.</summary>
    /// <param name="filePath">Путь к файлу шаблона.</param>
    /// <param name="dataModel">Модель страницы.</param>
    /// <returns>Готовая HTML-страница.</returns>
    string RenderFromFile(string filePath, object dataModel);

    /// <summary>Формирует страницу и записывает её в файл.</summary>
    /// <param name="inputFilePath">Путь к шаблону.</param>
    /// <param name="outputFilePath">Путь для записи результата.</param>
    /// <param name="dataModel">Модель страницы.</param>
    /// <returns>Записанная HTML-строка.</returns>
    string RenderToFile(string inputFilePath, string outputFilePath, object dataModel);
}

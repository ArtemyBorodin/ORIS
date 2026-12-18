using System.IO;
using System.Collections.Generic;

[HttpController("wiki")]
public class WikiController : ControllerBase
{
    private readonly CardRepository _repo = new CardRepository();

    [Get]
    public IHttpResponseType Cards()
    {
        var cards = _repo.GetAll();

        string templatePath = Path.Combine("static", "ColonizersWiki", "cards.html");
        string template = File.ReadAllText(templatePath);

        string html = TemplateEngine.Render(template, new { Cards = cards });

        return new HtmlResult(html);    
    }

    [Get]
    public IHttpResponseType Card([FromQuery] int id)
    {
        var card = _repo.GetById(id);

        if (card == null)
        {
            return new HtmlResult("<h1>Карточка не найдена</h1>");
        }

        string templatePath = Path.Combine("static", "ColonizersWiki", "card-detail.html");
        string template = File.ReadAllText(templatePath);

        string html = TemplateEngine.Render(template, card);

        return new HtmlResult(html);
    }

    [Get]
    public IHttpResponseType Search([FromQuery] string query)
    {
        // 1. Ищем карточки через репозиторий
        var cards = _repo.Search(query);

        // 2. Читаем тот же шаблон, что и для всех карточек
        string templatePath = Path.Combine("static", "ColonizersWiki", "cards.html");
        string template = File.ReadAllText(templatePath);

        // 3. Рендерим (передаем найденные карточки)
        string html = TemplateEngine.Render(template, new { Cards = cards });

        return new HtmlResult(html);
    }
}
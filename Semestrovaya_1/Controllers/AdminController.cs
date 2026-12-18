using System;
using System.Globalization;
using System.IO;
using System.Net;

[HttpController("admin")]
public class AdminController : ControllerBase
{
    private readonly UserRepository _userRepo = new UserRepository();

    public static bool IsAuthenticated = false;

    [Get]
    public IHttpResponseType LoginPage()
    {
        string templatePath = Path.Combine("static", "ColonizersWiki", "login.html");
        string html = File.ReadAllText(templatePath);
        return new HtmlResult(html);
    }

    [Post]
    public IHttpResponseType Login([FormData] string login, [FormData] string password)
    {
        var user = _userRepo.GetByLogin(login);

        Console.WriteLine($"DEBUG: Ищу {login}, нашел: {user?.Login}, пароль в БД: {user?.Password}");
        Console.WriteLine($"DEBUG: Из формы пришел пароль: '{password}', а в базе: '{user?.Password}'");
        if (user != null && user.Password == password)
        {
            IsAuthenticated = true;

            return new HtmlResult("<script>window.location.href='/connection/admin/dashboard';</script>");
        }
        else
        {
            return new HtmlResult("<h1>Неверный логин или пароль. <a href='/connection/admin/loginpage'>Назад</a></h1>");
        }
    }

    [Get]
    public IHttpResponseType Dashboard()
    {
        if (!IsAuthenticated)
            return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        var cards = new CardRepository().GetAll();

        string templatePath = Path.Combine("static", "ColonizersWiki", "admin.html");
        string template = File.ReadAllText(templatePath);


        string html = TemplateEngine.Render(template, new { Cards = cards });

        return new HtmlResult(html);
    }

    [Get]
    public IHttpResponseType Delete([FromQuery] int id)
    {
        if (!IsAuthenticated)
            return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        var repo = new CardRepository();
        repo.Delete(id);

        return new HtmlResult("<script>window.location.href='/connection/admin/dashboard';</script>");

    }

    [Get]
    public IHttpResponseType Edit([FromQuery] int id)
    {
        if (!IsAuthenticated)
            return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        var card = new CardRepository().GetById(id);
        if (card == null) return new HtmlResult("<h1>Карточка не найдена</h1>");

        string templatePath = Path.Combine("static", "ColonizersWiki", "edit.html");
        string template = File.ReadAllText(templatePath);

        string html = TemplateEngine.Render(template, card);
        return new HtmlResult(html);
    }

    [Post]
    public IHttpResponseType Save([FormData] int id, [FormData] string name, [FormData] string description,
         [FormData] string color, [FormData] string type, [FormData] string usage, [FormData] string frequency)
    {
        if (!IsAuthenticated)
            return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        var card = new Card
        {
            Id = id,
            Name = name,
            Description = description,
            Color = color,
            Type = type,
            Usage = usage,
            Frequency = frequency
        };

        new CardRepository().Update(card);
        return new HtmlResult("<script>window.location.href='/connection/admin/dashboard';</script>");
    }

    [Get]
    public IHttpResponseType Create()
    {
        if (!IsAuthenticated) return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        string template = File.ReadAllText(Path.Combine("static", "ColonizersWiki", "create.html"));
        return new HtmlResult(template);
    }

    [Post]
    public IHttpResponseType Create([FormData] string name, [FormData] string description, [FormData] string color,
                                [FormData] string type, [FormData] string usage, [FormData] string frequency)
    {
        if (!IsAuthenticated) return new HtmlResult("<script>window.location.href='/connection/admin/loginpage';</script>");

        var card = new Card
        {
            Name = name,
            Description = description,
            Color = color,
            Type = type,
            Usage = usage,
            Frequency = frequency
        };

        new CardRepository().Add(card);

        return new HtmlResult("<script>window.location.href='/connection/admin/dashboard';</script>");
    }
}
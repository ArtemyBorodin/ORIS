using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class TestController : BaseController
{
    [Get]
    public IHttpResult Index()
    {
        return Html("<h1>Hello from controller!</h1>");
    }

    [Get]
    public IHttpResult Hello()
    {
        return Html("<h1>Hello World!</h1>");
    }

    [Post]
    public IHttpResult Submit()
    {
        return Html("<h1>POST request processed</h1>");
    }

    [Get]
    public IHttpResult Details(int id, string name)
    {
        return Html($"<h1>ID: {id}, Name: {name}</h1>");
    }

    [Get]
    public IHttpResult Info()
    {
        return Json(new
        {
            Name = "Student",
            Course = "ORIS",
            Success = true
        });
    }

    [Post]
    public IHttpResult Echo(string demoUser, string message)
    {
        return Json(new
        {
            demoUser = demoUser,
            message = message
        });
    }

    // Задание 5: работа с контекстом запроса
    [Get]
    public IHttpResult RequestInfo()
    {
        return Json(new
        {
            method = Context.Request.HttpMethod,
            path = Context.Request.Url!.AbsolutePath,
            userAgent = Context.Request.UserAgent
        });
    }
}
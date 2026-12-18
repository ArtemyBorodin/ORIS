using System.Net;

public abstract class Handler
{
    protected Handler? Next { get; private set; }

    public void SetNext(Handler next)
    {
        Next = next;    
    }
    public abstract Task HandleAsync(HttpListenerContext context);
}
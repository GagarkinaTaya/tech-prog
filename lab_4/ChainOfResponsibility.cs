namespace lab_4;

public abstract class Handler
{
    protected Handler? nextHandler;

    public void SetNext(Handler handler)
    {
        nextHandler = handler;
    }

    public abstract void Handle(string request);
}

public class SalesAssistant : Handler
{
    public override void Handle(string request)
    {
        if (request == "размер")
        {
            Console.WriteLine("консультант: помогу подобрать нужный размер одежды");
        }
        else if (nextHandler != null)
        {
            nextHandler.Handle(request);
        }
    }
}

public class Stylist : Handler
{
    public override void Handle(string request)
    {
        if (request == "образ")
        {
            Console.WriteLine("стилист: помогу подобрать подходящий образ");
        }
        else if (nextHandler != null)
        {
            nextHandler.Handle(request);
        }
    }
}

public class Administrator : Handler
{
    public override void Handle(string request)
    {
        if (request == "жалоба")
        {
            Console.WriteLine("админ: помогу решить вашу проблему");
        }
        else if (nextHandler != null)
        {
            nextHandler.Handle(request);
        }
        else
        {
            Console.WriteLine("к сожалению, не можем обработать этот запрос((");
        }
    }
}
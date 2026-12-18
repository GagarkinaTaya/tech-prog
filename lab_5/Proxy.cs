namespace lab_5;

public interface DanceSchedule
{
    void ShowSchedule();
}

public class RealDanceSchedule : DanceSchedule
{
    public void ShowSchedule()
    {
        Console.WriteLine("расписание танцевальной студии:");
        Console.WriteLine("пн — афро");
        Console.WriteLine("вт — контемп");
        Console.WriteLine("ср — хипхоп");
        Console.WriteLine("чт — вог");
        Console.WriteLine("пт — хилс");
    }
}

public class ScheduleProxy : DanceSchedule
{
    private RealDanceSchedule realSchedule;
    private bool hasSubscription;

    public ScheduleProxy(bool hasSubscription)
    {
        this.hasSubscription = hasSubscription;
        realSchedule = new RealDanceSchedule();
    }

    public void ShowSchedule()
    {
        if (hasSubscription)
        {
            realSchedule.ShowSchedule();
        }
        else
        {
            Console.WriteLine("доступ запрещен. для просмотра расписания нужен абонемент");
        }
    }
}
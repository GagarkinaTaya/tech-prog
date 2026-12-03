namespace lab_3;

public interface NailPolish
{
    void Use();
}

public interface NailDrying
{
    void Dry();
}


public class RegularPolish : NailPolish
{
    public void Use()
    {
        Console.WriteLine("обычный лак");
    }
}

public class AirDrying : NailDrying
{
    public void Dry()
    {
        Console.WriteLine("сушка ногтей воздухом");
    }
}


public class GelPolish : NailPolish
{
    public void Use()
    {
        Console.WriteLine("гель-лак");
    }
}

public class UvLamp : NailDrying
{
    public void Dry()
    {
        Console.WriteLine("сушка уф лампой");
    }
}

public interface NailCareFactory
{
    NailPolish CreatePolish();
    NailDrying CreateDrying();
}

public class ClassicManicureFactory : NailCareFactory
{
    public NailPolish CreatePolish()
    {
        return new RegularPolish();
    }

    public NailDrying CreateDrying()
    {
        return new AirDrying();
    }
}

public class GelManicureFactory : NailCareFactory
{
    public NailPolish CreatePolish()
    {
        return new GelPolish();
    }

    public NailDrying CreateDrying()
    {
        return new UvLamp();
    }
}
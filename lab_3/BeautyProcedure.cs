namespace lab_3;

public interface BeautyProcedure
{
    void GetDescription();
}

public class Manicure : BeautyProcedure
{
    public void GetDescription()
    {
        Console.WriteLine("маник");
    }
}

public class Pedicure : BeautyProcedure
{
    public void GetDescription()
    {
        Console.WriteLine("педикюр");
    }
}

public abstract class BeautyProcedureFactory
{
    public abstract BeautyProcedure CreateProcedure();

    public void ShowProcedure()
    {
        BeautyProcedure procedure = CreateProcedure();
        procedure.GetDescription();
    }
}

public class ManicureFactory : BeautyProcedureFactory
{
    public override BeautyProcedure CreateProcedure()
    {
        return new Manicure();
    }
}

public class PedicureFactory : BeautyProcedureFactory
{
    public override BeautyProcedure CreateProcedure()
    {
        return new Pedicure();
    }
}

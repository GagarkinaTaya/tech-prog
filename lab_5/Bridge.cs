namespace lab_5;

public interface TrainingFormat
{
    void ConductTraining(string danceStyle);
}

public class GroupTraining : TrainingFormat
{
    public void ConductTraining(string danceStyle)
    {
        Console.WriteLine($"групповое занятие по направлению {danceStyle}");
    }
}

public class IndividualTraining : TrainingFormat
{
    public void ConductTraining(string danceStyle)
    {
        Console.WriteLine($"индив по направлению {danceStyle}");
    }
}

public abstract class DanceStyle
{
    protected TrainingFormat format;

    public DanceStyle(TrainingFormat format)
    {
        this.format = format;
    }

    public abstract void StartTraining();
}

public class Afro : DanceStyle
{
    public Afro(TrainingFormat format) : base(format) { }

    public override void StartTraining()
    {
        format.ConductTraining("афро");
    }
}

public class Contemporary : DanceStyle
{
    public Contemporary(TrainingFormat format) : base(format) { }

    public override void StartTraining()
    {
        format.ConductTraining("контемп");
    }
}

public class HipHop : DanceStyle
{
    public HipHop(TrainingFormat format) : base(format) { }

    public override void StartTraining()
    {
        format.ConductTraining("хипхоп");
    }
}

public class Vogue : DanceStyle
{
    public Vogue(TrainingFormat format) : base(format) { }

    public override void StartTraining()
    {
        format.ConductTraining("вог");
    }
}

public class Heels : DanceStyle
{
    public Heels(TrainingFormat format) : base(format) { }

    public override void StartTraining()
    {
        format.ConductTraining("хилс");
    }
}

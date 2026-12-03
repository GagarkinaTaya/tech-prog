namespace lab_3;

public class SalonSettings
{
    private static SalonSettings? instance;

    public string SalonName { get; private set; }
    public string OpeningTime { get; private set; }

    private SalonSettings()
    {
        SalonName = "Avocado";
        OpeningTime = "09:00";
    }

    public static SalonSettings GetInstance()
    {
        if (instance == null)
        {
            instance = new SalonSettings();
        }

        return instance;
    }
}
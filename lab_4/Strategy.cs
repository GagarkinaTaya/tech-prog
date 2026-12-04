namespace lab_4;

public interface ClothingStyle
{
    string CreateOutfit();
}

public class CasualStyle : ClothingStyle
{
    public string CreateOutfit()
    {
        return "джинсы, кофточка и угги";
    }
}

public class EveningStyle : ClothingStyle
{
    public string CreateOutfit()
    {
        return "платье, туфли, сумочка";
    }
}

public class SportStyle : ClothingStyle
{
    public string CreateOutfit()
    {
        return "штаны, футболка и кроссы";
    }
}

public class Wardrobe
{
    private ClothingStyle style;

    public Wardrobe(ClothingStyle style)
    {
        this.style = style;
    }

    public void SetStyle(ClothingStyle style)
    {
        this.style = style;
    }

    public void ShowOutfit()
    {
        Console.WriteLine(style.CreateOutfit());
    }
}
namespace lab_4;

public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public class WardrobeCollection
{
    private List<string> clothes = new List<string>();

    public void Add(string item)
    {
        clothes.Add(item);
    }

    public IIterator<string> CreateIterator()
    {
        return new ClothesIterator(clothes);
    }
}

public class ClothesIterator : IIterator<string>
{
    private List<string> clothes;
    private int position = 0;

    public ClothesIterator(List<string> clothes)
    {
        this.clothes = clothes;
    }

    public bool HasNext()
    {
        return position < clothes.Count;
    }

    public string Next()
    {
        if (!HasNext())
        {
            throw new InvalidOperationException("вещей больше нет хохохо");
        }

        return clothes[position++];
    }
}
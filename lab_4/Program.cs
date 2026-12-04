using lab_4;

Wardrobe wardrobe = new Wardrobe(new CasualStyle());

Console.WriteLine("повседневный образ:");
wardrobe.ShowOutfit();

wardrobe.SetStyle(new EveningStyle());

Console.WriteLine("вечерний образ:");
wardrobe.ShowOutfit();

wardrobe.SetStyle(new SportStyle());

Console.WriteLine("спортивный образ:");
wardrobe.ShowOutfit();

Console.WriteLine();




Handler consultant = new SalesAssistant();
Handler stylist = new Stylist();
Handler administrator = new Administrator();

consultant.SetNext(stylist);
stylist.SetNext(administrator);

Console.WriteLine("запрос 1: размер");
consultant.Handle("размер");

Console.WriteLine("запрос 2: образ");
consultant.Handle("образ");

Console.WriteLine("запрос 3: жалоба");
consultant.Handle("жалоба");

Console.WriteLine("запрос 4: доставка");
consultant.Handle("доставка");

Console.WriteLine();




WardrobeCollection clothesCollection = new WardrobeCollection();

clothesCollection.Add("платье");
clothesCollection.Add("джинсы");
clothesCollection.Add("рубашка");
clothesCollection.Add("юбка");
clothesCollection.Add("жакет");

IIterator<string> iterator = clothesCollection.CreateIterator();

Console.WriteLine("вещи в гардеробе:");

while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}

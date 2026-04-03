namespace Belchikov_453501.Domain.Entities;

public class SushiSet : Entity
{
    private List<SushiSetItem> _sushiSetItems = new();

    private SushiSet()
    {
    }

    public SushiSet(string name,int price, DateTime creationDate)
    {
        Name = name;
        Price = price;
        CreationDate = creationDate;
    }
    public string Name { get; private set; }
    
    public int Price { get; private set; }
    public DateTime CreationDate { get; private set; }

    public void ChangeData(string name, int price, DateTime dateTime)
    {
        Name = name;
        Price = price;
        CreationDate = dateTime;
    }

    public IReadOnlyCollection<SushiSetItem> SushiSetItems => _sushiSetItems.AsReadOnly();
}
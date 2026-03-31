namespace Belchikov_453501.Domain.Entities;

public class SushiSet : Entity
{
    private List<SushiSetItem> _sushiSetItems = new();

    private SushiSet()
    {
    }

    public SushiSet(string name, DateTime creationDate)
    {
        Name = name;
        CreationDate = creationDate;
    }
    public string Name { get; private set; }
    public DateTime CreationDate { get; private set; }

    public IReadOnlyCollection<SushiSetItem> SushiSetItems => _sushiSetItems.AsReadOnly();
}
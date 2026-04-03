namespace Belchikov_453501.Domain.Entities;

public class SushiSetItem : Entity
{
    private SushiSetItem()
    {
    }

    public SushiSetItem(Sushi sushiData, int? amount = 0)
    {
        SushiType = sushiData;
        if (amount != null) Amount = amount.Value;
    }
    public Sushi SushiType { get; private set; }
    public int? SushiSetId { get; private set; }
    public int Amount { get; private set; }
    // навигационное свойство объект класса группы, используя Include подгружаеться 
    public virtual SushiSet? SushiSet { get; private set; }

    public void AddToSet(int setId)
    {
        if (setId <= 0) return;
        SushiSetId = setId;
    }

    public void LeaveCourse() => SushiSetId = 0;

    public void ChangeAmount(int newAmount)
    {
        if (newAmount is <= 0 or >= 100) return;
        Amount = newAmount;
    }

    public void ChangeSushiType(Sushi sushiType)
    {
        SushiType = sushiType;
    }
}
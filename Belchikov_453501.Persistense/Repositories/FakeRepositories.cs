using System.Linq.Expressions;

namespace Belchikov_453501.Persistense.Repositories;

public class FakeSushiSetRepository : IRepository<SushiSet>
{
    private List<SushiSet> _sets;

    public FakeSushiSetRepository()
    {
        var random = new Random();
        _sets = new();
        var price = random.Next(300, 700);
        var set = new SushiSet("СуперПуперСет", price, DateTime.Now.AddHours(1));
        set.Id = 1;
        _sets.Add(set);
        price = random.Next(300, 700);
        set = new SushiSet("ДиетическийСуперСет", price, DateTime.Now.AddHours(1));
        set.Id = 2;

        _sets.Add(set);
    }


    public async Task<SushiSet?> GetByIdAsync(int id, CancellationToken cancellationToken = default,
        params Expression<Func<SushiSet, object>>[]? includesProperties)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<SushiSet>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        return await Task.Run(() => _sets, cancellationToken);
    }

    public async Task<IReadOnlyList<SushiSet>> ListAsync(Expression<Func<SushiSet, bool>>? filter,
        CancellationToken cancellationToken = default,
        params Expression<Func<SushiSet, object>>[]? includesProperties)
    {
        throw new NotImplementedException();
    }

    public async Task AddAsync(SushiSet entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(SushiSet entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(SushiSet entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<SushiSet?> FirstOrDefaultAsync(Expression<Func<SushiSet, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public class FakeSushiSetItemRepository : IRepository<SushiSetItem>
{
    private List<SushiSetItem> _items = new();

    public FakeSushiSetItemRepository()
    {
        int k = 1, count = 1;
        for (int i = 1; i <= 2; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                Random random = new Random();
                var item = new SushiSetItem(
                    new Sushi(
                        $"SushiSetItem №{k++}",
                        random.NextDouble() * 100 + 200,
                        random.Next(0, 2) == 1),
                    random.Next(1, 21));
                item.Id = count;
                count++;
                item.AddToSet(i);
                _items?.Add(item);
            }
        }
    }

    public async Task<SushiSetItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default,
        params Expression<Func<SushiSetItem, object>>[]? includesProperties)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<SushiSetItem>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<SushiSetItem>> ListAsync(Expression<Func<SushiSetItem, bool>>? filter,
        CancellationToken cancellationToken = default,
        params Expression<Func<SushiSetItem, object>>[]? includesProperties)
    {
        var data = _items.AsQueryable();
        if (filter is null) return data.ToList();
        return data.Where(filter).ToList();
    }

    public async Task AddAsync(SushiSetItem entity, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
    }

    public Task UpdateAsync(SushiSetItem entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(SushiSetItem entity, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
    }

    public async Task<SushiSetItem?> FirstOrDefaultAsync(Expression<Func<SushiSetItem, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
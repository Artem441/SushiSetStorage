namespace Belchikov_453501.Persistense.Repositories;

public class FakeUnitOfWork : IUnitOfWork
{
    private readonly Lazy<IRepository<SushiSet>> _sushiSetRepository;
    private readonly Lazy<IRepository<SushiSetItem>> _sushiSetItemRepository;
    public FakeUnitOfWork()
    {
        _sushiSetRepository = new Lazy<IRepository<SushiSet>>(()=>new FakeSushiSetRepository());
        _sushiSetItemRepository = new Lazy<IRepository<SushiSetItem>>(()=>new FakeSushiSetItemRepository());
    }

    public IRepository<SushiSetItem> SushiSetItemRepository => _sushiSetItemRepository.Value;
    public IRepository<SushiSet> SushiSetRepository => _sushiSetRepository.Value;
    public async Task SaveAllAsync()
    {
        await Task.CompletedTask;
    }

    public async Task DeleteDataBaseAsync()
    {
        await Task.CompletedTask;
    }

    public async Task CreateDataBaseAsync()
    {
        await Task.CompletedTask;
    }
}
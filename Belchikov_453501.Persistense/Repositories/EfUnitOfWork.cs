using Belchikov_453501.Persistense.Data;

namespace Belchikov_453501.Persistense.Repositories;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Lazy<IRepository<SushiSetItem>> _sushiSetItemRepository;
    private readonly Lazy<IRepository<SushiSet>> _sushiSetRepository;

    public EfUnitOfWork(AppDbContext context)
    {
        _context = context;
        _sushiSetItemRepository = new Lazy<IRepository<SushiSetItem>>(() => new EfRepository<SushiSetItem>(context));
        _sushiSetRepository = new Lazy<IRepository<SushiSet>>(() => new EfRepository<SushiSet>(context));
    }

    public IRepository<SushiSetItem> SushiSetItemRepository
        => _sushiSetItemRepository.Value;

    public IRepository<SushiSet> SushiSetRepository
        => _sushiSetRepository.Value;
    

    public async Task SaveAllAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteDataBaseAsync()
    {
        await _context.Database.EnsureDeletedAsync();
    }

    public async Task CreateDataBaseAsync()
    {
        await _context.Database.EnsureCreatedAsync();
    }
}
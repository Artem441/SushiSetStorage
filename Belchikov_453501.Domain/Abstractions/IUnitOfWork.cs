using Belchikov_453501.Domain.Entities;

namespace Belchikov_453501.Domain.Abstractions;

public interface IUnitOfWork
{
    IRepository<SushiSetItem> SushiSetItemRepository { get; }
    IRepository<SushiSet> SushiSetRepository { get; }
    public Task SaveAllAsync();
    public Task DeleteDataBaseAsync();
    public Task CreateDataBaseAsync();
}
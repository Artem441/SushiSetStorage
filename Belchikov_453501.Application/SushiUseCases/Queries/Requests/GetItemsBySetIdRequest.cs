namespace Belchikov_453501.Application.SushiUseCases.Queries.Requests;

public sealed record class GetItemsBySetIdRequest(int Id) : IRequest<IEnumerable<SushiSetItem>>
{
    
}
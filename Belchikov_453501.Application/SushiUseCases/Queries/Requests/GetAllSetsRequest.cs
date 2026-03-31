namespace Belchikov_453501.Application.SushiUseCases.Queries.Requests;

public sealed record class GetAllSetsRequest() : IRequest<IEnumerable<SushiSet>>
{
    
}
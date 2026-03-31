namespace Belchikov_453501.Application.SushiUseCases.Queries.Requests;

public sealed record class GetItemInfoByIdRequest(int Id) : IRequest<SushiSetItem?>
{
    
}
namespace Belchikov_453501.Application.SushiUseCases.Queries.Requests;

public sealed record class GetSetInfoByIdRequest(int Id) : IRequest<SushiSet?>
{
    
}
namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record class UpdateSetRequest(string Name,int Price, DateTime CreationDate, int Id) : IRequest
{
    
}
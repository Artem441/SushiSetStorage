namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record class CreateItemRequest(string Name, double Calorie, bool Diet, int Amount) : IRequest
{
    
}
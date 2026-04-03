namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record class UpdateItemRequest(string Name, double Calorie, bool Diet, int Amount, int Id) : IRequest
{
    
}
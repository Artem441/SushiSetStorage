namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record class CreateSetRequest(string Name, int Price, DateTime CreationDate) : IRequest<SushiSet>
{
}
namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record MoveItemToSetCommand(int ItemId, int NewSetId) : IRequest;
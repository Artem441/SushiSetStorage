namespace Belchikov_453501.Application.SushiUseCases.Commands.Requests;

public sealed record class AddSushiSetItemToSetCommand(
    string Name,
    int Calorie,
    bool Diet,
    int Amount,
    int SetId) : IRequest<SushiSetItem>;

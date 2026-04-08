using Belchikov_453501.Application.SushiUseCases.Commands.Requests;

namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

internal class AddSushiSetItemToSetCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<AddSushiSetItemToSetCommand, SushiSetItem>
{
    public async Task<SushiSetItem> Handle(AddSushiSetItemToSetCommand request, CancellationToken cancellationToken)
    {
        var item = new SushiSetItem(new Sushi(request.Name, request.Calorie, request.Diet), request.Amount);
        item.AddToSet(request.SetId);
        await unitOfWork.SushiSetItemRepository.AddAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
        return item;
    }
}


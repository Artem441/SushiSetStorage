using Belchikov_453501.Application.SushiUseCases.Commands.Requests;

namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

internal class MoveItemToSetCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<MoveItemToSetCommand>
{
    public async Task Handle(MoveItemToSetCommand request, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.SushiSetItemRepository
            .GetByIdAsync(request.ItemId, cancellationToken);
        if (item is null) return;
        item.AddToSet(request.NewSetId);
        await unitOfWork.SushiSetItemRepository.UpdateAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
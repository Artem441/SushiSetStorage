namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

using Requests;

internal class DeleteItemRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteItemRequest>
{
    public async Task Handle(DeleteItemRequest request, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.SushiSetItemRepository.GetByIdAsync(request.Id, cancellationToken);
        if (item is  null) return;
        
        await unitOfWork.SushiSetItemRepository.DeleteAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
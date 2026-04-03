namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;
using Requests;

public class UpdateItemRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateItemRequest>
{
    public async Task Handle(UpdateItemRequest request, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.SushiSetItemRepository.GetByIdAsync(request.Id, cancellationToken);
        if (item is null) return;
        Sushi newSushiType = new Sushi(request.Name, request.Calorie, request.Diet);
        item.ChangeSushiType(newSushiType);
        item.ChangeAmount(request.Amount);
        
        await unitOfWork.SushiSetItemRepository.UpdateAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
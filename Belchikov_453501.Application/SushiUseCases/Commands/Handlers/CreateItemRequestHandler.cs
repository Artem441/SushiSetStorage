using Belchikov_453501.Application.SushiUseCases.Commands.Requests;

namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

public class CreateItemRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateItemRequest>
{
    public async Task Handle(CreateItemRequest request, CancellationToken cancellationToken)
    {
        var item = new SushiSetItem(new Sushi(request.Name, request.Calorie, request.Diet), request.Amount);
        await unitOfWork.SushiSetItemRepository.AddAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
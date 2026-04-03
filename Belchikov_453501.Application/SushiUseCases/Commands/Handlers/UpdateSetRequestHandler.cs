namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

using Requests;

public class UpdateSetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateSetRequest>
{
    public async Task Handle(UpdateSetRequest request, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.SushiSetRepository.GetByIdAsync(request.Id, cancellationToken);
        if (item is null) return;
        item.ChangeData(request.Name, request.Price, request.CreationDate);
        await unitOfWork.SushiSetRepository.UpdateAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
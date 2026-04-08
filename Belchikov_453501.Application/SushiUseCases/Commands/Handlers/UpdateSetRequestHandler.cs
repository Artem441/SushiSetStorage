namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

using Requests;

public class UpdateSetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateSetRequest>
{
    public async Task Handle(UpdateSetRequest request, CancellationToken cancellationToken)
    {
        var set = await unitOfWork.SushiSetRepository.GetByIdAsync(request.Id, cancellationToken);
        if (set is null) return;
        set.ChangeData(request.Name, request.Price, request.CreationDate);
        await unitOfWork.SushiSetRepository.UpdateAsync(set, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;

using Requests;

internal class DeleteSetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteSetRequest>
{
    public async Task Handle(DeleteSetRequest request, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.SushiSetRepository.GetByIdAsync(request.Id, cancellationToken);
        if (item is  null) return;
        
        await unitOfWork.SushiSetRepository.DeleteAsync(item, cancellationToken);
        await unitOfWork.SaveAllAsync();
    }
}
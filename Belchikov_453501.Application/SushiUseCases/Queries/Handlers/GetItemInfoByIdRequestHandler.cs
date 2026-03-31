namespace Belchikov_453501.Application.SushiUseCases.Queries.Handlers;

using Requests;

public class GetItemInfoByIdRequestHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetItemInfoByIdRequest, SushiSetItem?>
{
    public async Task<SushiSetItem?> Handle(GetItemInfoByIdRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.SushiSetItemRepository.GetByIdAsync(request.Id,cancellationToken);
    }
}
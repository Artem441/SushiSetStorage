namespace Belchikov_453501.Application.SushiUseCases.Queries.Handlers;

using Requests;

internal class GetItemsBySetIdRequestHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetItemsBySetIdRequest, IEnumerable<SushiSetItem>>
{
    public async Task<IEnumerable<SushiSetItem>> Handle(GetItemsBySetIdRequest request,
        CancellationToken cancellationToken)
    {
        return await unitOfWork.SushiSetItemRepository.ListAsync(i => 
            i.SushiSetId == request.Id,
            cancellationToken);
    }
}
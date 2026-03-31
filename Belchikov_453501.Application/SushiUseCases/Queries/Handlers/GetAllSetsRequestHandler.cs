namespace Belchikov_453501.Application.SushiUseCases.Queries.Handlers;

using Requests;

internal class GetAllSetsRequestHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllSetsRequest, IEnumerable<SushiSet>>
{
    public async Task<IEnumerable<SushiSet>> Handle(GetAllSetsRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.SushiSetRepository.ListAllAsync(cancellationToken);
    }
}
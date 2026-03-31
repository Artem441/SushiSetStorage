namespace Belchikov_453501.Application.SushiUseCases.Queries.Handlers;

using Requests;
internal class GetSetInfoByIdRequestHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetSetInfoByIdRequest, SushiSet?>
{
    public async Task<SushiSet?> Handle(GetSetInfoByIdRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.SushiSetRepository.GetByIdAsync(request.Id,cancellationToken);
    }
}

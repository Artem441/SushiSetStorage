namespace Belchikov_453501.Application.SushiUseCases.Commands.Handlers;
using Requests;

public class CreateSetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateSetRequest,SushiSet>
{
    public async Task<SushiSet> Handle(CreateSetRequest request, CancellationToken cancellationToken)
    {
        var set = new SushiSet(request.Name,request.Price, request.CreationDate);
        await unitOfWork.SushiSetRepository.AddAsync(set, cancellationToken);
        await unitOfWork.SaveAllAsync();
        return set;
    }
}
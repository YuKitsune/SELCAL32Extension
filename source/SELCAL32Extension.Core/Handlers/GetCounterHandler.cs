using MediatR;
using SELCAL32Extension.Core.Contracts;

namespace SELCAL32Extension.Core.Handlers;

public class GetCounterHandler(Counter counter) : IRequestHandler<GetCounterRequest, int>
{
    public Task<int> Handle(GetCounterRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(counter.Value);
}

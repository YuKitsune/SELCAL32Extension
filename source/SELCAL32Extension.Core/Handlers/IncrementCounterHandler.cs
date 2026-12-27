using MediatR;
using SELCAL32Extension.Core.Contracts;

namespace SELCAL32Extension.Core.Handlers;

public class IncrementCounterHandler(Counter counter) : IRequestHandler<IncrementCounterRequest, int>
{
    public Task<int> Handle(IncrementCounterRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(counter.Increment());
}

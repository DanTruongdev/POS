using MediatR;
using Microsoft.Extensions.Logging;
using SCADA.System.Application.Interfaces;

namespace SCADA.System.Application.Common.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    public CachingBehavior(ICacheService cacheService, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var cacheKey = $"{requestName}_{request.GetHashCode()}";

        var cachedResponse = await _cacheService.GetAsync<TResponse>(cacheKey, cancellationToken);
        if (cachedResponse != null)
        {
            _logger.LogInformation("Returning cached response for {RequestName}", requestName);
            return cachedResponse;
        }

        var response = await next();

        await _cacheService.SetAsync(cacheKey, response, cancellationToken);
        _logger.LogInformation("Cached response for {RequestName}", requestName);

        return response;
    }
}

using BuildingBlocks.CQRS;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BuildingBlocks.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : ICommand<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }
        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling request: Type={Type} Request={Request} Response= {Response}", typeof(TRequest).Name, request, typeof(TResponse).Name);
            var timer = new Stopwatch();
            timer.Start();
            var response = next();
            timer.Stop();
            if(timer.ElapsedMilliseconds > 3000)
            {
                _logger.LogWarning("Request took longer than expected: Type={Type} Request={Request} Response= {Response} ElapsedMilliseconds={ElapsedMilliseconds}", typeof(TRequest).Name, request, typeof(TResponse).Name, timer.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogInformation("Request completed: Type={Type} Request={Request} Response= {Response} ElapsedMilliseconds={ElapsedMilliseconds}", typeof(TRequest).Name, request, typeof(TResponse).Name, timer.ElapsedMilliseconds);
            }

            return response;
        }
    }
}

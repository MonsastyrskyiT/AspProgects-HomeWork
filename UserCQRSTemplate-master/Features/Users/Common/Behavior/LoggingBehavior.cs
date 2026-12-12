using MediatR;
using System.Diagnostics;

namespace UserCQRSTemplate.Features.Users.Common.Behavior
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            _logger.LogInformation("Request {RequestName}", requestName);
            var timer = Stopwatch.StartNew();
            try
            {
                var responce = await next();
                timer.Stop();
                if (timer.ElapsedMilliseconds > 500)
                {
                    _logger.LogWarning("Slow request {RequestName} finished processing in {ElapsedMilliseconds}",
                        requestName, timer.ElapsedMilliseconds);
                }
                else
                {
                    _logger.LogInformation("Request {RequestName} finished processing in {ElapsedMilliseconds}",

                        requestName, timer.ElapsedMilliseconds);
                }
                return responce;
            }
            catch (Exception ex)
            {
                timer.Stop();
                _logger.LogError(ex, "Error in processing {RequestName} after {ElapsedMilliseconds}",
                    requestName, timer.ElapsedMilliseconds);
                throw;
            }
        }
    }
}

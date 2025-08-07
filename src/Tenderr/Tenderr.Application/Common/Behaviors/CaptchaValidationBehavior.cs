using MediatR;
using Tenderr.Application.Common.Interfaces;
using Tenderr.Infrastructure.Captcha;

namespace Tenderr.Application.Common.Behaviors;

public class CaptchaValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ICaptchaProtectedCommand
{
    private readonly ICaptchaService _captchaService;

    public CaptchaValidationBehavior(ICaptchaService captchaService) => _captchaService = captchaService;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        var isTokenValid = await _captchaService.VerifyAsync(request.CaptchaToken, cancellationToken);
        Console.WriteLine("ITS WORKING");
        if (!isTokenValid)
        {
            // Here, you should return a proper error response.
            // This requires your TResponse to have a common way to represent errors.
            // For example, using a Result object or throwing a specific exception.
            // For simplicity, we'll throw an exception here.
            throw new ApplicationException("CAPTCHA validation failed.");
        }


        // Token is valid, continue to the next item in the pipeline (the actual handler)
        return await next();
    }
}

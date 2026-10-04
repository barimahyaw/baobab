using FluentValidation;
using Baobab.SharedKernel.Domain.Results;
using MediatR;

namespace Baobab.SharedKernel.Application.Behaviors;

public sealed class ValidationPipelineBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResult
{
    private readonly IEnumerable<IValidator<TRequest>> _validators = validators;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var results = await Task.WhenAll(
                _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

            Error[] errors = [.. results
                .SelectMany(result => result.Errors)
                .Where(failure => failure != null)
                .Select(failure => new Error(
                    string.IsNullOrWhiteSpace(failure.PropertyName)
                        ? "validation_error"
                        : failure.PropertyName,
                    failure.ErrorMessage))
                .Distinct()];

            if (errors.Length != 0)
            {
                return CreateValidationResult(errors);
            }
        }

        return await next(cancellationToken);
    }

    private static readonly Func<Error[], TResponse> CreateValidationResult = BuildValidationResultFactory();

    private static Func<Error[], TResponse> BuildValidationResultFactory()
    {
        var responseType = typeof(TResponse);

        if (responseType == typeof(Result))
            return errors => (TResponse)(object)ValidationResult.WithErrors(errors);

        if (responseType.IsGenericType)
        {
            var definition = responseType.GetGenericTypeDefinition();
            var dataType = responseType.GetGenericArguments()[0];

            if (definition == typeof(ResultT<>))
            {
                var withErrors = typeof(ValidationResultT<>)
                    .MakeGenericType(dataType)
                    .GetMethod(nameof(ValidationResultT<object>.WithErrors))!;

                return errors => (TResponse)withErrors.Invoke(null, [errors])!;
            }

            if (definition == typeof(PaginatedResult<>))
            {
                var failure = responseType.GetMethod(nameof(PaginatedResult<object>.Failure))!;

                return errors => (TResponse)failure.Invoke(null, [errors])!;
            }
        }

        return _ => throw new InvalidOperationException(
            $"Validation failed, but {nameof(ValidationPipelineBehavior<TRequest, TResponse>)} cannot create a failure " +
            $"result of type {responseType}. Return {nameof(Result)}, {nameof(ResultT<object>)}<T> or " +
            $"{nameof(PaginatedResult<object>)}<T> from requests that have validators.");
    }
}

using Baobab.SharedKernel.Application.Behaviors;
using Baobab.SharedKernel.Domain.Results;
using FluentValidation;
using MediatR;

namespace Baobab.SharedKernel.UnitTests.Application;

public class ValidationPipelineBehaviorTests
{
    private sealed record CreateCustomer(string Email) : IRequest<Result>;

    private sealed class CreateCustomerValidator : AbstractValidator<CreateCustomer>
    {
        public CreateCustomerValidator(Func<string, CancellationToken, Task<bool>> isEmailAvailable)
        {
            RuleFor(x => x.Email).NotEmpty();
            RuleFor(x => x.Email).MustAsync(isEmailAvailable).WithMessage("Email is taken");
        }
    }

    private sealed record RegisterCustomer(string Email) : IRequest<ResultT<Guid>>;

    private sealed record ListCustomers(int PageSize) : IRequest<PaginatedResult<string>>;

    private sealed record CustomResult(bool Succeeded, Error[] Messages) : IResult;

    private sealed record RenameCustomer(string Name) : IRequest<CustomResult>;

    private static InlineValidator<T> FailingValidator<T>(string message)
    {
        var validator = new InlineValidator<T>();
        validator.RuleFor(x => x).Must(_ => false).WithMessage(message);
        return validator;
    }

    private static Task<TResponse> Handle<TRequest, TResponse>(
        TRequest request,
        IValidator<TRequest> validator,
        Func<TResponse> handler,
        CancellationToken? cancellationToken = null)
        where TRequest : IRequest<TResponse>
        where TResponse : IResult
        => new ValidationPipelineBehavior<TRequest, TResponse>([validator])
            .Handle(request, _ => Task.FromResult(handler()), cancellationToken ?? TestContext.Current.CancellationToken);

    [Fact]
    public async Task Async_rules_are_evaluated_without_throwing()
    {
        var validator = new CreateCustomerValidator((_, _) => Task.FromResult(false));

        var result = await Handle(new CreateCustomer("taken@example.com"), validator, Result.Success);

        Assert.False(result.Succeeded);
        Assert.IsType<ValidationResult>(result);
        Assert.Contains(result.Messages, e => e.Message == "Email is taken");
    }

    [Fact]
    public async Task Request_reaches_the_handler_when_async_rules_pass()
    {
        var validator = new CreateCustomerValidator((_, _) => Task.FromResult(true));

        var result = await Handle(new CreateCustomer("free@example.com"), validator, Result.Success);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Cancellation_token_is_passed_to_async_rules()
    {
        using var cts = new CancellationTokenSource();
        CancellationToken observed = default;
        var validator = new CreateCustomerValidator((_, token) =>
        {
            observed = token;
            return Task.FromResult(true);
        });

        await Handle(new CreateCustomer("free@example.com"), validator, Result.Success, cts.Token);

        Assert.Equal(cts.Token, observed);
    }

    [Fact]
    public async Task Failed_validation_on_a_value_returning_request_returns_a_ValidationResultT()
    {
        var result = await Handle(
            new RegisterCustomer(""),
            FailingValidator<RegisterCustomer>("Email is required"),
            () => ResultT<Guid>.Success(Guid.CreateVersion7()));

        Assert.False(result.Succeeded);
        Assert.IsType<ValidationResultT<Guid>>(result);
        Assert.IsAssignableFrom<IValidationResult>(result);
        Assert.Contains(result.Messages, e => e.Message == "Email is required");
    }

    [Fact]
    public async Task Failed_validation_on_a_paginated_request_returns_a_failed_PaginatedResult()
    {
        var result = await Handle(
            new ListCustomers(0),
            FailingValidator<ListCustomers>("Page size must be positive"),
            () => PaginatedResult<string>.Success([], 0, 1, 10));

        Assert.False(result.Succeeded);
        Assert.Contains(result.Messages, e => e.Message == "Page size must be positive");
    }

    [Fact]
    public async Task Failed_validation_on_an_unsupported_result_type_explains_the_problem()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Handle(
            new RenameCustomer(""),
            FailingValidator<RenameCustomer>("Name is required"),
            () => new CustomResult(true, [])));

        Assert.Contains(nameof(CustomResult), exception.Message);
    }
}

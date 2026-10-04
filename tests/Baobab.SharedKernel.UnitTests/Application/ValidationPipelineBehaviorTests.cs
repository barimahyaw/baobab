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
}

using FluentValidation;
using MediatR;

namespace Application.Commands;

public static class CreateAccount
{
    public record Command(string Email) : IRequest<System.Guid>;

    public class Handler : IRequestHandler<Command, System.Guid>
    {
        public Task<System.Guid> Handle(Command request, CancellationToken ct)
        {
            // In production, persist Account aggregate and emit AccountCreated.
            return Task.FromResult(System.Guid.NewGuid());
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}

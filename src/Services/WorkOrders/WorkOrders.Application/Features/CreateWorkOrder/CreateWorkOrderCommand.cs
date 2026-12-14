using Blocks.Core.Constraints;
using Blocks.Core.Contracts;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.CreateWorkOrder;

public record CreateWorkOrderCommand(
    string Title,
    string? Description,
    int VehicleId,
    int CustomerId,
    int Odometer,
    int? MechanicId) : IRequest<IdResponse>;

public sealed class CreateWorkOrderCommandValidator : AbstractValidator<CreateWorkOrderCommand>
{
    public CreateWorkOrderCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(MaxLength.C64).WithMessage($"Title must not exceed {MaxLength.C64} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(MaxLength.C256).WithMessage($"Description must not exceed {MaxLength.C256} characters.")
            .When(x => x.Description is not null);

        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("Vehicle ID must be greater than 0.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("Customer ID must be greater than 0.");

        RuleFor(x => x.Odometer)
            .GreaterThanOrEqualTo(0).WithMessage("Odometer cannot be negative.");

        RuleFor(x => x.MechanicId)
            .GreaterThan(0).WithMessage("Mechanic ID must be greater than 0.")
            .When(x => x.MechanicId.HasValue);
    }
} 